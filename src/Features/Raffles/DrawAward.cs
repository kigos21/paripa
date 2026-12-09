using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Paripa.Domain;
using Paripa.Infra;
using Paripa.Shared.Enums;
using Paripa.Shared.Services;

namespace Paripa.Features.Raffles;

static class DrawAward
{
  public sealed class Handler(AppDbContext dbContext, UserService userService)
  {
    public async Task<IResult> HandleAsync(
      int raffleId,
      int prizeId,
      string authUserId,
      CancellationToken ct
    )
    {
      // Preserve the route's not-found ordering, then recheck under the raffle lock below.
      var prize = await dbContext.Prizes.SingleOrDefaultAsync(
        item => item.Id == prizeId && item.RaffleId == raffleId,
        ct
      );
      if (prize is null)
        return Results.NotFound("Prize not found");

      var raffle = await dbContext.Raffles.SingleOrDefaultAsync(item => item.Id == raffleId, ct);
      if (raffle is null)
        return Results.NotFound("Raffle not found");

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

      // The raffle row lock serializes draws, so this count includes this winner
      // and cannot race another draw for the same raffle.
      var expectedWinnerCount = await dbContext
        .Prizes.Where(p => p.RaffleId == currentRaffle.Id)
        .SumAsync(p => (long)p.Quantity, ct);

      var actualWinnerCount = await dbContext.Winners.LongCountAsync(
        w => w.Prize.RaffleId == currentRaffle.Id,
        ct
      );

      if (actualWinnerCount >= expectedWinnerCount)
      {
        raffle.State = RaffleState.Done;
        raffle.DoneAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(ct);
      }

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

        return await handler.HandleAsync(raffleId, prizeId, authUserId, ct);
      }
    );
  }
}
