using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Paripa.Domain;
using Paripa.Infra;
using Paripa.Shared.Enums;
using Paripa.Shared.Lib;
using Paripa.Shared.Services;

namespace Paripa.Features.Raffles;

static class JoinRaffle
{
  public sealed record Request(int? SlotNumber);

  public sealed record Response();

  public sealed class Validator : AbstractValidator<Request>
  {
    public Validator()
    {
      RuleFor(x => x.SlotNumber).GreaterThan(0);
    }
  }

  public sealed class Handler(AppDbContext dbContext, UserService userService)
  {
    public async Task<IResult> HandleAsync(
      Request request,
      string authUserId,
      Raffle raffle,
      CancellationToken ct
    )
    {
      // If there is limited slots, check if request.SlotNumber is not null, and is a valid
      // slot number within the limit
      if (raffle.SlotsCount is int limit)
      {
        if (request.SlotNumber is not int slotNumber || slotNumber < 1 || slotNumber > limit)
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

        var alreadyJoined = await dbContext.Slots.AnyAsync(
          s => s.RaffleId == raffle.Id && s.Participant != null && s.Participant.UserId == user.Id,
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
          RaffleId = raffle.Id,
          SlotNumber = request.SlotNumber,
        };

        await dbContext.Slots.AddAsync(newSlot, ct);

        await dbContext.SaveChangesAsync(ct);

        await transaction.CommitAsync(ct);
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
        AppDbContext dbContext,
        ClaimsPrincipal user,
        IValidator<Request> validator,
        Handler handler,
        CancellationToken ct
      ) =>
      {
        var authUserId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (authUserId is null)
        {
          return Results.Unauthorized();
        }

        var raffle = await dbContext.Raffles.SingleOrDefaultAsync(r => r.Id == id, ct);
        if (raffle == null)
        {
          return Results.NotFound();
        }

        if (raffle.State != RaffleState.Open)
        {
          return Results.BadRequest();
        }

        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
        {
          return Results.ValidationProblem(validationResult.ToDictionary());
        }

        return await handler.HandleAsync(request, authUserId, raffle, ct);
      }
    );
  }
}
