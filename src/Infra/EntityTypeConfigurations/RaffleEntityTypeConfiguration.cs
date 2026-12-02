using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Paripa.Domain;
using Paripa.Shared.Enums;

namespace Paripa.Infra.EntityTypeConfigurations;

class RaffleEntityTypeConfiguration : IEntityTypeConfiguration<Raffle>
{
  public void Configure(EntityTypeBuilder<Raffle> b)
  {
    b.ToTable(t =>
    {
      t.HasCheckConstraint("chk_raffles_slots_count", "\"slots_count\" > 0");
    });

    b.Property(r => r.State).HasDefaultValue(RaffleState.Draft);

    b.Property(r => r.Name).HasMaxLength(100);
    b.Property(r => r.About).HasMaxLength(10000);
    b.Property(r => r.Policies).HasMaxLength(10000);
  }
}
