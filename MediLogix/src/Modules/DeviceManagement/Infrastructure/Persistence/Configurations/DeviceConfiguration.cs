using MediLogix.src.Modules.DeviceManagement.Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediLogix.src.Modules.DeviceManagement.Infrastructure.Persistence.Configurations;

public sealed class DeviceConfiguration : IEntityTypeConfiguration<Device>
{
    public void Configure(EntityTypeBuilder<Device> builder)
    {
        builder
            .HasKey(e => e.Id);

        builder
            .HasOne(e => e.CurrentLocation)
            .WithOne(e => e.Device)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(e => e.Description)
            .WithOne(e => e.Device)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder
            .Property(e => e.EmployeeId)
            .IsRequired(false);

        builder
            .HasOne(e => e.FinancialInfo)
            .WithOne(e => e.Device)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(e => e.Model)
            .WithOne(e => e.Device)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(e => e.OperatingTerms)
            .WithOne(e => e.Device)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(e => e.PeriodicVerification)
            .WithOne(e => e.Device)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(e => e.WarrantyAndMaintenance)
            .WithOne(e => e.Device)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(e => e.Failures)
            .WithOne(e => e.Device)
            .HasForeignKey(e => e.DeviceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(e => e.Pieces)
            .WithOne(e => e.Device)
            .HasForeignKey(e => e.DeviceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(e => e.MetrologyReports)
            .WithOne(e => e.Device)
            .HasForeignKey(e => e.DeviceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(e => e.DomainEvents);
    }
}
