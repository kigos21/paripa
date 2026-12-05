using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Paripa.Domain;

namespace Paripa.Infra.EntityTypeConfigurations;

class SlotEntityTypeConfiguration : IEntityTypeConfiguration<Slot>
{
  public void Configure(EntityTypeBuilder<Slot> b)
  {
    b.HasIndex(s => new { s.RaffleId, s.SlotNumber }).IsUnique();
  }
}
