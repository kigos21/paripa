using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Paripa.Infra;
using Paripa.Shared.Services;

namespace Paripa.Features.Slots;

static class GetSlotInfo
{
  public sealed class Handler(AppDbContext dbContext, UserService userService)
  {
    public async Task<IResult> HandleAsync(int raffleId, string authUserId, CancellationToken ct)
    {
      var user = await userService.GetOrCreateAsync(authUserId, ct);

      var raffle = await dbContext.Raffles.SingleOrDefaultAsync(
        raffle => raffle.Id == raffleId,
        ct
      );

      if (raffle == null)
        return Results.NotFound();

      var participant = await dbContext
        .Slots.Where(s =>
          s.RaffleId == raffleId && s.Participant != null && s.Participant.UserId == user.Id
        )
        .Include(s => s.Participant)
        .SingleOrDefaultAsync(ct);

      return Results.Ok(participant);
    }
  }

  public static void MapEndpoint(IEndpointRouteBuilder app)
  {
    app.MapGet(
      "/api/raffles/{id:int}/slot",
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
