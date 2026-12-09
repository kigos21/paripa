using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Paripa.Infra;
using Paripa.Shared.Enums;
using Paripa.Shared.Services;

namespace Paripa.Features.Raffles;

static class CloseRaffle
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

      if (raffle.State != RaffleState.Open)
        return Results.BadRequest("Only open raffles can be closed");

      raffle.State = RaffleState.Closed;
      raffle.ClosedAt = DateTime.UtcNow;

      await dbContext.SaveChangesAsync(ct);

      return Results.NoContent();
    }
  }

  public static void MapEndpoint(IEndpointRouteBuilder app)
  {
    app.MapPatch(
      "/api/raffles/{id:int}/close",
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
