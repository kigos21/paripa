using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Paripa.Domain;
using Paripa.Infra;
using Paripa.Shared.Enums;
using Paripa.Shared.Services;

namespace Paripa.Features.Raffles;

static class CancelRaffle
{
  public sealed class Handler(AppDbContext dbContext)
  {
    public async Task<IResult> HandleAsync(
      // Request request,
      Raffle raffle,
      CancellationToken ct
    )
    {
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
      async (
        int id,
        ClaimsPrincipal user,
        UserService userService,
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

        var raffle = await dbContext.Raffles.SingleOrDefaultAsync(r => r.Id == id, ct);
        if (raffle == null)
          return Results.NotFound();

        var userRecord = await userService.GetOrCreateAsync(authUserId, ct);

        if (userRecord.Id != raffle.UserId)
          return Results.Unauthorized();

        return await handler.HandleAsync(raffle, ct);
      }
    );
  }
}
