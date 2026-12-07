using Microsoft.EntityFrameworkCore;
using Paripa.Domain;
using Paripa.Infra.EntityTypeConfigurations;

namespace Paripa.Infra;

class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
  public const string Schema = "paripa";

  public DbSet<Participant> Participants => Set<Participant>();
  public DbSet<Prize> Prizes => Set<Prize>();
  public DbSet<Raffle> Raffles => Set<Raffle>();
  public DbSet<Slot> Slots => Set<Slot>();
  public DbSet<User> Users => Set<User>();
  public DbSet<Winner> Winners => Set<Winner>();

  public DbSet<EmailOutboxMessage> EmailOutboxMessages => Set<EmailOutboxMessage>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.HasDefaultSchema(Schema);

    // Configure entities
    new ParticipantEntityTypeConfiguration().Configure(modelBuilder.Entity<Participant>());
    new PrizeEntityTypeConfiguration().Configure(modelBuilder.Entity<Prize>());
    new RaffleEntityTypeConfiguration().Configure(modelBuilder.Entity<Raffle>());
    new SlotEntityTypeConfiguration().Configure(modelBuilder.Entity<Slot>());
    new UserEntityTypeConfiguration().Configure(modelBuilder.Entity<User>());
    new WinnerEntityTypeConfiguration().Configure(modelBuilder.Entity<Winner>());
    new EmailOutboxMessageEntityTypeConfiguration().Configure(modelBuilder.Entity<EmailOutboxMessage>());
  }
}
