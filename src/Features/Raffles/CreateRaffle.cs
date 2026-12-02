using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;
using Paripa.Domain;
using Paripa.Infra;
using Paripa.Shared.Enums;
using Paripa.Shared.Services;

namespace Paripa.Features.Raffles;

static class CreateRaffle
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
    public async Task<IResult> HandleAsync(Request request, string authUserId, CancellationToken ct)
    {
      var user = await userService.GetOrCreateAsync(authUserId, ct);

      var raffle = new Raffle
      {
        User = user,
        Name = request.Name,
        SlotsCount = request.SlotsCount,
        DrawDate = request.DrawDate,
        CreatedAt = DateTime.UtcNow,
        About = request.About,
        Policies = request.Policies,
        State = RaffleState.Draft,
      };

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
      await dbContext.Raffles.AddAsync(raffle, ct);
      await dbContext.SaveChangesAsync(ct);

      return Results.Created($"api/raffles/{raffle.Id}", raffle);
    }
  }

  public static void MapEndpoint(IEndpointRouteBuilder app)
  {
    app.MapPost(
      "/api/raffles",
      async (
        Request request,
        ClaimsPrincipal user,
        IValidator<Request> validator,
        Handler handler,
        CancellationToken ct
      ) =>
      {
        var authUserId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (authUserId is null)
        {
          return Results.Unauthorized();
        }

        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
        {
          return Results.ValidationProblem(validationResult.ToDictionary());
        }

        return await handler.HandleAsync(request, authUserId, ct);
      }
    );
  }
}
