using MediLogix.src.Modules.DeviceManagement.Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediLogix.src.Modules.DeviceManagement.Infrastructure.Persistence.Configurations;

public sealed class WarrantyAndMaintenanceConfiguration : IEntityTypeConfiguration<WarrantyAndMaintenance>
{
    public void Configure(EntityTypeBuilder<WarrantyAndMaintenance> builder)
    {
        builder
            .HasKey(e => e.Id);

        builder
            .Property(e => e.ContractNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder
            .Property(e => e.MaintenanceContract)
            .IsRequired()
            .HasMaxLength(100);

        builder
            .Property(e => e.Provider)
            .IsRequired()
            .HasMaxLength(50);

        builder
            .Property(e => e.ServiceAgent)
            .IsRequired()
            .HasMaxLength(50);

        builder
            .Property(e => e.ExpirationDate)
            .IsRequired();
    }
}
