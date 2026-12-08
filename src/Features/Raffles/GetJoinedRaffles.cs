using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Paripa.Infra;
using Paripa.Shared.Services;

namespace Paripa.Features.Raffles;

static class GetJoinedRaffles
{
  public sealed class Handler(AppDbContext dbContext, UserService userService)
  {
    public async Task<IResult> HandleAsync(string authUserId, CancellationToken ct)
    {
      var user = await userService.GetOrCreateAsync(authUserId, ct);

      var raffles = await dbContext
        .Slots.Where(s => s.Participant != null && s.Participant.UserId == user.Id)
        .Select(s => s.Raffle)
        .Distinct()
        .AsNoTracking()
        .ToListAsync(ct);

      return Results.Ok(raffles);
    }
  }

  public static void MapEndpoint(IEndpointRouteBuilder app)
  {
    app.MapGet(
      "/api/raffles/joined",
      async (ClaimsPrincipal user, Handler handler, CancellationToken ct) =>
      {
        var authUserId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (authUserId is null)
        {
          return Results.Unauthorized();
        }

        return await handler.HandleAsync(authUserId, ct);
      }
    );
  }
}
