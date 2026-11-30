using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Paripa.Domain;

namespace Paripa.Infra.EntityTypeConfigurations;

class PrizeEntityTypeConfiguration : IEntityTypeConfiguration<Prize>
{
  public void Configure(EntityTypeBuilder<Prize> b)
  {
    b.ToTable(t =>
    {
      t.HasCheckConstraint("chk_prizes_quantity", "\"quantity\" > 0");
    });

    b.Property(p => p.Quantity).HasPrecision(10, 2);

    b.Property(p => p.Name).HasMaxLength(50);
  }
}
