using MediLogix.src.Modules.DeviceManagement.Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediLogix.src.Modules.DeviceManagement.Infrastructure.Persistence.Configurations;

public sealed class FinancialInfoConfiguration : IEntityTypeConfiguration<FinancialInfo>
{
    public void Configure(EntityTypeBuilder<FinancialInfo> builder)
    {
        builder
            .HasKey(e => e.Id);

        builder
            .Property(e => e.AcquisitionPrice)
            .IsRequired();

        builder
            .Property(e => e.Currency)
            .IsRequired()
            .HasMaxLength(10);
    }
}
