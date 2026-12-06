using System.Security.Claims;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Paripa.Domain;
using Paripa.Infra;
using Paripa.Shared.Enums;
using Paripa.Shared.Services;

namespace Paripa.Features.Prizes;

static class GetAvailablePrizes
{
  public sealed record Request();

  public sealed record Response();

  public sealed class Validator : AbstractValidator<Request>
  {
    public Validator() { }
  }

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

      if (raffle.UserId != user.Id)
        return Results.Forbid();

      var availablePrizes = await dbContext
        .Prizes.AsNoTracking()
        .Where(p => p.RaffleId == raffle.Id)
        .Select(p => new
        {
          p.Id,
          p.Name,
          p.Tier,
          TotalQuantity = p.Quantity,
          RemainingQuantity = p.Quantity - p.Winners.Count(),
        })
        .Where(p => p.RemainingQuantity > 0)
        .ToListAsync(ct);

      return Results.Ok(availablePrizes);
    }
  }

  public static void MapEndpoint(IEndpointRouteBuilder app)
  {
    app.MapGet(
      "/api/raffles/{id:int}/prizes",
      async (
        int id,
        // Request request,
        ClaimsPrincipal user,
        // IValidator<Request> validator,
        Handler handler,
        CancellationToken ct
      ) =>
      {
        var authUserId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (authUserId is null)
        {
          return Results.Unauthorized();
        }

        // var validationResult = await validator.ValidateAsync(request, ct);
        // if (!validationResult.IsValid)
        // {
        //   return Results.ValidationProblem(validationResult.ToDictionary());
        // }

        return await handler.HandleAsync( /*request,*/
          id,
          authUserId,
          ct
        );
      }
    );
  }
}
