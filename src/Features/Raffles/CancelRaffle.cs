using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Paripa.Infra;
using Paripa.Shared.Enums;
using Paripa.Shared.Services;

namespace Paripa.Features.Raffles;

static class CancelRaffle
{
  public sealed class Handler(AppDbContext dbContext, UserService userService)
  {
    public async Task<IResult> HandleAsync(int raffleId, string authUserId, CancellationToken ct)
    {
      var raffle = await dbContext.Raffles.SingleOrDefaultAsync(item => item.Id == raffleId, ct);
      if (raffle is null)
        return Results.NotFound();

      var user = await userService.GetOrCreateAsync(authUserId, ct);
      if (user.Id != raffle.UserId)
        return Results.Unauthorized();

      if (raffle.State == RaffleState.Closed)
        return Results.BadRequest("Cannot cancel a closed raffle");

      if (raffle.State == RaffleState.Done)
        return Results.BadRequest("Cannot cancel an already done raffle");

      if (raffle.State == RaffleState.Cancelled)
        return Results.NoContent();

      raffle.State = RaffleState.Cancelled;
      raffle.CancelledAt = DateTime.UtcNow;

      await dbContext.SaveChangesAsync(ct);

      return Results.NoContent();
    }
  }

  public static void MapEndpoint(IEndpointRouteBuilder app)
  {
    app.MapPatch(
      "/api/raffles/{id:int}/cancel",
      async (int id, ClaimsPrincipal user, Handler handler, CancellationToken ct) =>
      {
        var authUserId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (authUserId is null)
        {
          return Results.Unauthorized();
        }

        return await handler.HandleAsync(id, authUserId, ct);
      }
    );
  }
}
