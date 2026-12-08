using System.Net.Mail;
using System.Security.Claims;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Paripa.Domain;
using Paripa.Infra;
using Paripa.Shared.Enums;
using Paripa.Shared.Lib;
using Paripa.Shared.Services;

namespace Paripa.Features.Raffles;

static class JoinRaffle
{
  public sealed record Request(int? SlotNumber);

  public sealed class Validator : AbstractValidator<Request>
  {
    public Validator()
    {
      RuleFor(x => x.SlotNumber).GreaterThan(0);
    }
  }

  public sealed class Handler(
    AppDbContext dbContext,
    UserService userService,
    IValidator<Request> validator
  )
  {
    public async Task<IResult> HandleAsync(
      Request request,
      string authUserId,
      string email,
      int raffleId,
      CancellationToken ct
    )
    {
      if (!await dbContext.Raffles.AnyAsync(raffle => raffle.Id == raffleId, ct))
        return Results.NotFound();

      var validationResult = await validator.ValidateAsync(request, ct);
      if (!validationResult.IsValid)
        return Results.ValidationProblem(validationResult.ToDictionary());

      if (
        email.Length > 320
        || !MailAddress.TryCreate(email, out var address)
        || address.Address != email
      )
      {
        return Results.ValidationProblem(
          new Dictionary<string, string[]>
          {
            ["email"] = ["An email address is required to join this raffle."],
          }
        );
      }

      await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);
      try
      {
        var user = await userService.GetOrCreateAsync(authUserId, ct);

        // Serialize concurrent join requests from this user.
        await dbContext
          .Users.FromSqlInterpolated($"SELECT * FROM paripa.users WHERE id = {user.Id} FOR UPDATE")
          .AsNoTracking()
          .SingleAsync(ct);

        // Recheck current state and snapshot the raffle name under the same lock as drawing.
        var currentRaffle = await dbContext
          .Raffles.FromSqlInterpolated(
            $"SELECT * FROM paripa.raffles WHERE id = {raffleId} FOR UPDATE"
          )
          .AsNoTracking()
          .SingleOrDefaultAsync(ct);

        if (currentRaffle is null)
          return Results.NotFound();

        if (currentRaffle.State != RaffleState.Open)
          return Results.Conflict("This raffle is not open for entries.");

        if (
          currentRaffle.SlotsCount is int limit
          && (request.SlotNumber is not int slotNumber || slotNumber < 1 || slotNumber > limit)
        )
        {
          return Results.ValidationProblem(
            new Dictionary<string, string[]>
            {
              [nameof(Request.SlotNumber)] =
              [
                $"Slot number is required and must be between 1 and {limit}.",
              ],
            }
          );
        }

        var alreadyJoined = await dbContext.Slots.AnyAsync(
          s =>
            s.RaffleId == currentRaffle.Id
            && s.Participant != null
            && s.Participant.UserId == user.Id,
          ct
        );

        if (alreadyJoined)
          return Results.Conflict("You have already joined this raffle.");

        var ticketSerial = SerialGenerator.GenerateUniqueSerial();

        var newParticipant = new Participant
        {
          JoinedAt = DateTime.UtcNow,
          UserId = user.Id,
          TicketSerialNumber = ticketSerial,
        };

        await dbContext.Participants.AddAsync(newParticipant, ct);

        var newSlot = new Slot
        {
          Participant = newParticipant,
          RaffleId = currentRaffle.Id,
          SlotNumber = request.SlotNumber,
        };

        await dbContext.Slots.AddAsync(newSlot, ct);

        // The entry and notification are committed together. No email is sent in this request.
        dbContext.EmailOutboxMessages.Add(
          new EmailOutboxMessage
          {
            Participant = newParticipant,
            Recipient = email,
            Subject = "Your raffle entry is confirmed",
            Body =
              $"You have successfully joined {currentRaffle.Name}.\n"
              + $"Ticket: {ticketSerial}\n"
              + (request.SlotNumber is int number ? $"Slot: {number}\n" : ""),
          }
        );

        await dbContext.SaveChangesAsync(ct);

        await transaction.CommitAsync(ct);
      }
      catch (DbUpdateException exception)
        when (exception.InnerException
            is PostgresException
            {
              SqlState: PostgresErrorCodes.UniqueViolation,
              ConstraintName: "ix_slots_raffle_id_slot_number"
            }
        )
      {
        await transaction.RollbackAsync(ct);
        return Results.Conflict("This slot is already occupied.");
      }
      catch
      {
        await transaction.RollbackAsync(ct);
        throw;
      }

      return Results.Created();
    }
  }

  public static void MapEndpoint(IEndpointRouteBuilder app)
  {
    app.MapPost(
      "/api/raffles/{id:int}/join",
      async (
        int id,
        Request request,
        ClaimsPrincipal user,
        Handler handler,
        CancellationToken ct
      ) =>
      {
        var authUserId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (authUserId is null)
        {
          return Results.Unauthorized();
        }

        // Read the recipient from the validated token, never from the request body.
        var email = user.FindFirstValue(ClaimTypes.Email) ?? user.FindFirstValue("email") ?? "";
        return await handler.HandleAsync(request, authUserId, email, id, ct);
      }
    );
  }
}
