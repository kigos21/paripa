using Microsoft.EntityFrameworkCore;
using Paripa.Infra;
using Paripa.Shared.Enums;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();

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

  //   if (builder.Environment.IsDevelopment())
  //   {
  //     options
  //       .UseSeeding((db, _) => DatabaseSeeder.Seed((AppDbContext)db))
  //       .UseAsyncSeeding(
  //         (db, _, cancellationToken) => DatabaseSeeder.SeedAsync((AppDbContext)db, cancellationToken)
  //       );
  //   }
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();
