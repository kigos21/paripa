using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Paripa.Domain;
using Paripa.Infra;
using Paripa.Shared.Enums;
using Paripa.Shared.Services;

namespace Paripa.Features.Raffles;

static class DrawAward
{
  public sealed record Request();

  public sealed record Response();

  public sealed class Validator : AbstractValidator<Request>
  {
    public Validator() { }
  }

  public sealed class Handler(AppDbContext dbContext, UserService userService)
  {
    public async Task<IResult> HandleAsync(
      string authUserId,
      Raffle raffle,
      Prize prize,
      CancellationToken ct
    )
    {
      var user = await userService.GetOrCreateAsync(authUserId, ct);

      await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);

      // All draws for this raffle must acquire this lock first.
      // This prevents awarding the last award to two or more people on concurrent requests
      // and prevents the same user from winning twice.
      var currentRaffle = await dbContext
        .Raffles.FromSqlInterpolated(
          $"SELECT * FROM paripa.raffles WHERE id = {raffle.Id} FOR UPDATE"
        )
        .AsNoTracking()
        .SingleOrDefaultAsync(ct);

      if (currentRaffle is null)
        return Results.NotFound("Raffle not found.");

      if (currentRaffle.UserId != user.Id)
        return Results.Forbid();

      if (currentRaffle.State != RaffleState.Closed)
        return Results.Conflict("Raffle must be closed before drawing.");

      // Read current prize data after acquiring the raffle lock.
      var currentPrize = await dbContext
        .Prizes.AsNoTracking()
        .SingleOrDefaultAsync(p => p.Id == prize.Id && p.RaffleId == currentRaffle.Id, ct);

      if (currentPrize is null)
        return Results.NotFound("Prize not found in this raffle.");

      var awardedCount = await dbContext.Winners.CountAsync(w => w.PrizeId == currentPrize.Id, ct);

      if (awardedCount >= currentPrize.Quantity)
        return Results.Conflict("All units of this prize have been awarded.");

      // Exclude every entry belonging to a user who already won.
      var eligibleSlots = dbContext.Slots.Where(s =>
        s.RaffleId == currentRaffle.Id
        && s.Participant != null
        && !dbContext.Winners.Any(w =>
          w.Prize.RaffleId == currentRaffle.Id && w.Participant.UserId == s.Participant!.UserId
        )
      );

      var count = await eligibleSlots.CountAsync(ct);

      if (count == 0)
        return Results.Conflict("No eligible participants remain.");

      var skip = Random.Shared.Next(count);

      var participant = await eligibleSlots
        .OrderBy(s => s.Id)
        .Skip(skip)
        .Select(s => s.Participant!)
        .FirstOrDefaultAsync(ct);

      if (participant is null)
        return Results.Conflict("No eligible participants remain.");

      var winner = new Winner
      {
        PrizeId = currentPrize.Id,
        ParticipantId = participant.Id,
        DrawnAt = DateTime.UtcNow,
      };

      dbContext.Winners.Add(winner);

      await dbContext.SaveChangesAsync(ct);
      await transaction.CommitAsync(ct);

      return Results.Ok(new { winner });
    }
  }

  public static void MapEndpoint(IEndpointRouteBuilder app)
  {
    app.MapPost(
      "/api/raffles/{raffleId:int}/prizes/{prizeId:int}",
      async (
        int raffleId,
        int prizeId,
        // Request request,
        ClaimsPrincipal user,
        // IValidator<Request> validator,
        AppDbContext dbContext,
        Handler handler,
        CancellationToken ct
      ) =>
      {
        var authUserId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (authUserId is null)
        {
          return Results.Unauthorized();
        }

        var prize = await dbContext.Prizes.SingleOrDefaultAsync(
          p => p.Id == prizeId && p.RaffleId == raffleId,
          ct
        );
        if (prize is null)
          return Results.NotFound("Prize not found");

        var raffle = await dbContext.Raffles.SingleOrDefaultAsync(r => r.Id == raffleId, ct);
        if (raffle is null)
          return Results.NotFound("Raffle not found");

        // var validationResult = await validator.ValidateAsync(request, ct);
        // if (!validationResult.IsValid)
        // {
        //   return Results.ValidationProblem(validationResult.ToDictionary());
        // }

        return await handler.HandleAsync(authUserId, raffle, prize, ct);
      }
    );
  }
}
