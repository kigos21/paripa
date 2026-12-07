using System.Security.Claims;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Paripa.Infra;
using Paripa.Shared.Services;

namespace Paripa.Features.Winners;

static class GetRaffleWinners
{
  public sealed record Request();

  public sealed record Response();

  public sealed class Validator : AbstractValidator<Request>
  {
    public Validator() { }
  }

  public sealed class Handler(AppDbContext dbContext, UserService userService)
  {
    public async Task<IResult> HandleAsync( /*Request request,*/
      int raffleId,
      string authUserId,
      CancellationToken ct
    )
    {
      var user = await userService.GetOrCreateAsync(authUserId, ct);
      var raffle = await dbContext.Raffles.SingleAsync(r => raffleId == r.Id, ct);
      if (user.Id != raffle.UserId)
        return Results.Forbid();

      var winners = await dbContext
        .Winners.AsNoTracking()
        .Where(w => w.Prize.RaffleId == raffleId)
        .Include(w => w.Participant)
          .ThenInclude(p => p.User)
        .Include(w => w.Prize)
        .ToListAsync(ct);

      return Results.Ok(winners);
    }
  }

  public static void MapEndpoint(IEndpointRouteBuilder app)
  {
    app.MapGet(
      "/api/raffles/{id:int}/winners",
      async (int id, ClaimsPrincipal user, Handler handler, CancellationToken ct) =>
      {
        var authUserId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (authUserId is null)
        {
          return Results.Unauthorized();
        }

        return await handler.HandleAsync( /*request,*/
          id,
          authUserId,
          ct
        );
      }
    );
  }
}
