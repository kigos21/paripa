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

static class UpdateRaffle
{
  public sealed record NewPrize(string ItemName, double Quantity, int Tier);

  public sealed record Request(
    string Name,
    List<NewPrize> NewPrizes,
    int? SlotsCount,
    DateTime? DrawDate,
    string? About,
    string? Policies
  );

  public sealed record Response();

  public sealed class Validator : AbstractValidator<Request>
  {
    public Validator()
    {
      RuleFor(x => x.Name).NotEmpty().MaximumLength(100);

      RuleFor(x => x.NewPrizes).NotEmpty();

      RuleForEach(x => x.NewPrizes)
        .NotNull()
        .ChildRules(prize =>
        {
          prize.RuleFor(x => x.ItemName).NotEmpty().MaximumLength(50);

          prize
            .RuleFor(x => x.Quantity)
            .Must(quantity => double.IsFinite(quantity) && quantity > 0)
            .WithMessage("Quantity must be a finite number greater than zero.");

          prize.RuleFor(x => x.Tier).GreaterThan(0);
        });

      RuleFor(x => x.SlotsCount).GreaterThan(0);

      RuleFor(x => x.DrawDate)
        .GreaterThan(_ => DateTime.UtcNow)
        .WithMessage("Draw date must be in the future.");

      RuleFor(x => x.About).MaximumLength(10000);

      RuleFor(x => x.Policies).MaximumLength(10000);
    }
  }

  public sealed class Handler(AppDbContext dbContext, UserService userService)
  {
    public async Task<IResult> HandleAsync(
      Request request,
      string authUserId,
      Raffle raffle,
      CancellationToken ct
    )
    {
      var user = await userService.GetOrCreateAsync(authUserId, ct);

      if (user.Id != raffle.UserId)
        return Results.Unauthorized();

      if (raffle.State != RaffleState.Draft)
        return Results.BadRequest("Raffle is not in Draft state");

      raffle.Name = request.Name;
      raffle.SlotsCount = request.SlotsCount;
      raffle.DrawDate = request.DrawDate;
      raffle.About = request.About;
      raffle.Policies = request.Policies;

      var prevPrizes = await dbContext.Prizes.Where(p => p.RaffleId == raffle.Id).ToListAsync(ct);

      dbContext.Prizes.RemoveRange(prevPrizes);

      var newPrizes = request
        .NewPrizes.Select(p => new Prize
        {
          Name = p.ItemName,
          Quantity = p.Quantity,
          Tier = p.Tier,
          Raffle = raffle,
        })
        .ToList();

      await dbContext.Prizes.AddRangeAsync(newPrizes, ct);
      await dbContext.SaveChangesAsync(ct);

      return Results.NoContent();
    }
  }

  public static void MapEndpoint(IEndpointRouteBuilder app)
  {
    app.MapPut(
      "/api/raffles/{id:int}",
      async (
        int id,
        Request request,
        ClaimsPrincipal user,
        IValidator<Request> validator,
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

        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
        {
          return Results.ValidationProblem(validationResult.ToDictionary());
        }

        return await handler.HandleAsync(request, authUserId, raffle, ct);
      }
    );
  }
}
