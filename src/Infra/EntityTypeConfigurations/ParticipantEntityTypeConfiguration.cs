using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Paripa.Domain;

namespace Paripa.Infra.EntityTypeConfigurations;

class ParticipantEntityTypeConfiguration : IEntityTypeConfiguration<Participant>
{
  public void Configure(EntityTypeBuilder<Participant> b) { }
}
