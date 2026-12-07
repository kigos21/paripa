using System.Security.Claims;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Paripa.Features.Participants;
using Paripa.Features.Prizes;
using Paripa.Features.Raffles;
using Paripa.Features.Winners;
using Paripa.Infra;
using Paripa.Shared.Enums;
using Paripa.Shared.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// OpenAPI
builder.Services.AddOpenApi();

// Request validation and API errors
builder.Services.AddValidation();
builder.Services.AddProblemDetails();
builder.Services.AddValidatorsFromAssemblyContaining<Program>(includeInternalTypes: true);

// Register request handlers
builder.Services.AddScoped<CreateRaffle.Handler>();
builder.Services.AddScoped<GetCreatedRaffles.Handler>();
builder.Services.AddScoped<JoinRaffle.Handler>();
builder.Services.AddScoped<GetRaffleParticipants.Handler>();
builder.Services.AddScoped<UpdateRaffle.Handler>();
builder.Services.AddScoped<CancelRaffle.Handler>();
builder.Services.AddScoped<CloseRaffle.Handler>();
builder.Services.AddScoped<DrawAward.Handler>();
builder.Services.AddScoped<GetAvailablePrizes.Handler>();
builder.Services.AddScoped<GetRaffleWinners.Handler>();
builder.Services.AddScoped<PublishRaffle.Handler>();
builder.Services.AddScoped<GetJoinedRaffles.Handler>();

// Register shared services
builder.Services.AddScoped<UserService>();

// Health
builder.Services.AddHealthChecks();

// Serializer options
builder.Services.ConfigureHttpJsonOptions(options =>
{
  options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
  options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
  ?? throw new InvalidOperationException("Connection string" + "'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
{
  options
    .UseNpgsql(connectionString, options =>
    {
      options.MigrationsHistoryTable("__EFMigrationsHistory", AppDbContext.Schema);

      // Enums
      options.MapEnum<RaffleState>(schemaName: AppDbContext.Schema);
    })
    .UseSnakeCaseNamingConvention();
});

// Authentication
var supabaseUrl = builder.Configuration["Supabase:Url"]
  ?? throw new InvalidOperationException("Supabase URL is missing.");

var issuer = $"{supabaseUrl.TrimEnd('/')}/auth/v1";

builder
  .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
  .AddJwtBearer(options =>
  {
    options.Authority = issuer;
    options.Audience = "authenticated";
    options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();

    options.MapInboundClaims = true;

    options.TokenValidationParameters = new TokenValidationParameters
    {
      ValidIssuer = issuer,
      ValidateIssuerSigningKey = true,
      ClockSkew = TimeSpan.FromSeconds(30),
      NameClaimType = ClaimTypes.Email,
    };
  });

// Authorization
var requireAuthPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();

builder.Services.AddAuthorizationBuilder().SetFallbackPolicy(requireAuthPolicy);

var app = builder.Build();

// ------------------------------------------------------------------------------------------------

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
  app.MapOpenApi().AllowAnonymous();
}

app.UseHttpsRedirection();

app.UseStatusCodePages();

app.UseAuthentication();
app.UseAuthorization();

// Map endpoints
CreateRaffle.MapEndpoint(app);
GetCreatedRaffles.MapEndpoint(app);
JoinRaffle.MapEndpoint(app);
GetRaffleParticipants.MapEndpoint(app);
UpdateRaffle.MapEndpoint(app);
CancelRaffle.MapEndpoint(app);
CloseRaffle.MapEndpoint(app);
DrawAward.MapEndpoint(app);
GetAvailablePrizes.MapEndpoint(app);
GetRaffleWinners.MapEndpoint(app);
PublishRaffle.MapEndpoint(app);
GetJoinedRaffles.MapEndpoint(app);

app.MapHealthChecks("api/health").AllowAnonymous();

app.Run();
