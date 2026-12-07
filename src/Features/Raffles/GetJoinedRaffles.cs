using System.Security.Claims;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Paripa.Domain;
using Paripa.Infra;
using Paripa.Shared.Enums;
using Paripa.Shared.Services;

namespace Paripa.Features.Raffles;

static class GetJoinedRaffles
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
      string authUserId,
      CancellationToken ct
    )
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
      async (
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
          authUserId,
          ct
        );
      }
    );
  }
}
