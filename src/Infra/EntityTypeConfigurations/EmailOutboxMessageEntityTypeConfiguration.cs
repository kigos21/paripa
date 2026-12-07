using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Paripa.Domain;

namespace Paripa.Infra.EntityTypeConfigurations;

class EmailOutboxMessageEntityTypeConfiguration : IEntityTypeConfiguration<EmailOutboxMessage>
{
  public void Configure(EntityTypeBuilder<EmailOutboxMessage> b)
  {
    b.Property(m => m.NotificationType).HasMaxLength(100);
    b.Property(m => m.Recipient).HasMaxLength(320);
    b.Property(m => m.Subject).HasMaxLength(200);
    b.Property(m => m.LastError).HasMaxLength(1000);

    b.HasOne(m => m.Participant).WithMany().HasForeignKey(m => m.ParticipantId);
    b.HasIndex(m => new { m.ParticipantId, m.NotificationType }).IsUnique();
    b.HasIndex(m => new { m.NextAttemptAt, m.CreatedAt })
      .HasFilter("sent_at IS NULL AND failed_at IS NULL");
  }
}
