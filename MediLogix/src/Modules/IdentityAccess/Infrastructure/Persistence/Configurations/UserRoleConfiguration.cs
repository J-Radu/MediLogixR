using MediLogix.src.Modules.IdentityAccess.Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediLogix.src.Modules.IdentityAccess.Infrastructure.Persistence.Configurations;

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("UserRoles", "IdentityAccess");

        builder.HasKey(ur => new { ur.UserId, ur.RoleId });

        builder.Property(ur => ur.AssignedAt)
            .IsRequired();
    }
}
