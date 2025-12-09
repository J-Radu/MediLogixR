using MediLogix.src.Modules.DeviceManagement.Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediLogix.src.Modules.DeviceManagement.Infrastructure.Persistence.Configurations;

public sealed class FailureConfiguration : IEntityTypeConfiguration<Failure>
{
    public void Configure(EntityTypeBuilder<Failure> builder)
    {
        builder
            .HasKey(e => e.Id);

        builder
            .Property(e => e.DeviceId)
            .IsRequired();

        builder
            .Property(e => e.FailureType)
            .HasMaxLength(50);

        builder
            .Property(e => e.FailureDescription)
            .HasMaxLength(500);
    }
}
