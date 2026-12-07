using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Paripa.Infra;
using Paripa.Shared.Enums;

namespace Paripa.Features.Raffles;

static class PublishRaffle
{
  public sealed class Handler(AppDbContext dbContext)
  {
    public async Task<IResult> HandleAsync(int id, string authUserId, CancellationToken ct)
    {
      await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);

      var raffle = await dbContext
        .Raffles.FromSqlInterpolated($"SELECT * FROM paripa.raffles WHERE id = {id} FOR UPDATE")
        .AsNoTracking()
        .SingleOrDefaultAsync(ct);

      if (raffle is null)
      {
        return TypedResults.NotFound();
      }

      var isOwner = await dbContext.Users.AnyAsync(
        u => u.Id == raffle.UserId && u.AuthUserId == authUserId,
        ct
      );

      if (!isOwner)
      {
        return TypedResults.Forbid();
      }

      // Repeating publish does not change PublishedAt.
      if (raffle.State == RaffleState.Open)
      {
        return TypedResults.NoContent();
      }

      if (raffle.State != RaffleState.Draft)
      {
        return TypedResults.Problem(
          statusCode: StatusCodes.Status409Conflict,
          detail: "Only draft raffles can be published."
        );
      }

      var hasPrizes = await dbContext.Prizes.AnyAsync(p => p.RaffleId == id, ct);

      if (!hasPrizes)
      {
        return TypedResults.Problem(
          statusCode: StatusCodes.Status409Conflict,
          detail: "Add at least one prize before publishing."
        );
      }

      if (raffle.DrawDate is DateTime date && date <= DateTime.UtcNow)
      {
        return TypedResults.Problem(
          statusCode: StatusCodes.Status409Conflict,
          detail: "The draw date must be in the future."
        );
      }

      await dbContext
        .Raffles.Where(r => r.Id == id)
        .ExecuteUpdateAsync(
          setters =>
            setters
              .SetProperty(r => r.State, RaffleState.Open)
              .SetProperty(r => r.PublishedAt, DateTime.UtcNow),
          ct
        );

      await transaction.CommitAsync(ct);

      return TypedResults.NoContent();
    }
  }

  public static void MapEndpoint(IEndpointRouteBuilder app)
  {
    app.MapPatch(
        "/api/raffles/{id:int}/publish",
        async Task<IResult> (int id, ClaimsPrincipal user, Handler handler, CancellationToken ct) =>
        {
          var authUserId = user.FindFirstValue(ClaimTypes.NameIdentifier);

          if (string.IsNullOrWhiteSpace(authUserId))
          {
            return TypedResults.Unauthorized();
          }

          return await handler.HandleAsync(id, authUserId, ct);
        }
      )
      .RequireAuthorization()
      .WithName("PublishRaffle")
      .WithSummary("Publish an owned draft raffle")
      .Produces(StatusCodes.Status204NoContent)
      .Produces(StatusCodes.Status401Unauthorized)
      .Produces(StatusCodes.Status403Forbidden)
      .Produces(StatusCodes.Status404NotFound)
      .ProducesProblem(StatusCodes.Status409Conflict);
  }
}
