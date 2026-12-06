using System.Security.Claims;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Paripa.Domain;
using Paripa.Infra;
using Paripa.Shared.Enums;
using Paripa.Shared.Services;

namespace Paripa.Features.Participants;

static class GetRaffleParticipants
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
