using System.Security.Claims;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Paripa.Infra;
using Paripa.Shared.Enums;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// OpenAPI
builder.Services.AddOpenApi();

// Request validation and API errors
builder.Services.AddValidation();
builder.Services.AddProblemDetails();

// Health
builder.Services.AddHealthChecks();

// Serializer options
builder.Services.ConfigureHttpJsonOptions(options =>
{
  options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
});

var connectionString =
  builder.Configuration.GetConnectionString("DefaultConnection")
  ?? throw new InvalidOperationException("Connection string" + "'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
{
  options
    .UseNpgsql(
      connectionString,
      options =>
      {
        options.MigrationsHistoryTable("__EFMigrationsHistory", AppDbContext.Schema);

        // Enums
        options.MapEnum<RaffleState>(schemaName: AppDbContext.Schema);
      }
    )
    .UseSnakeCaseNamingConvention();
});

// Authentication
var supabaseUrl =
  builder.Configuration["Supabase:Url"]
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
  app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseStatusCodePages();

app.UseAuthentication();
app.UseAuthorization();

// Map endpoints
app.MapGet(
  "api/me",
  (ClaimsPrincipal user) =>
  {
    return TypedResults.Ok(new { user });
  }
);

app.MapHealthChecks("api/health").AllowAnonymous();

app.Run();
