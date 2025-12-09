using MediLogix.src.Modules.DeviceManagement.Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediLogix.src.Modules.DeviceManagement.Infrastructure.Persistence.Configurations;

public sealed class CurrentLocationConfiguration : IEntityTypeConfiguration<CurrentLocation>
{
    public void Configure(EntityTypeBuilder<CurrentLocation> builder)
    {
        builder
            .HasKey(e => e.Id);

        builder
            .Property(e => e.IMS)
            .IsRequired()
            .HasMaxLength(50);

        builder
            .Property(e => e.Department)
            .IsRequired()
            .HasMaxLength(50);

        builder
            .Property(e => e.Localization)
            .IsRequired()
            .HasMaxLength(100);

        builder
            .Property(e => e.Status)
            .IsRequired()
            .HasMaxLength(20);
    }
}
