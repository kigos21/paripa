using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Paripa.Domain;

namespace Paripa.Infra.EntityTypeConfigurations;

class UserEntityTypeConfiguration : IEntityTypeConfiguration<User>
{
  public void Configure(EntityTypeBuilder<User> b)
  {
    b.Property(u => u.FirstName).HasMaxLength(100);
    b.Property(u => u.LastName).HasMaxLength(100);
    b.Property(u => u.Address).HasMaxLength(300);

    b.HasIndex(u => u.AuthUserId).IsUnique().HasDatabaseName("ux_users_auth_user_id3");
  }
}
