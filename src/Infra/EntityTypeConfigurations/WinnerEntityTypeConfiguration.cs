using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Paripa.Domain;

namespace Paripa.Infra.EntityTypeConfigurations;

class WinnerEntityTypeConfiguration : IEntityTypeConfiguration<Winner>
{
  public void Configure(EntityTypeBuilder<Winner> b) { }
}
