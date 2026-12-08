using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Paripa.Infra;
using Paripa.Shared.Services;

namespace Paripa.Features.Participants;

static class GetRaffleParticipants
{
  public sealed class Handler(AppDbContext dbContext, UserService userService)
  {
    public async Task<IResult> HandleAsync(int raffleId, string authUserId, CancellationToken ct)
    {
      var user = await userService.GetOrCreateAsync(authUserId, ct);

      var participants = await dbContext
        .Slots.AsNoTracking()
        .Where(s => s.RaffleId == raffleId && s.Participant != null)
        .Select(s => s.Participant)
        // .Distinct()
        .ToListAsync(ct);

      return Results.Ok(participants);
    }
  }

  public static void MapEndpoint(IEndpointRouteBuilder app)
  {
    app.MapGet(
      "/api/raffles/{id:int}/participants",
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
