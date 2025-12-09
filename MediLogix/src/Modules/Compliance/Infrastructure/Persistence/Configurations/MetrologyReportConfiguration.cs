using MediLogix.src.Modules.Compliance.Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediLogix.src.Modules.Compliance.Infrastructure.Persistence.Configurations;

public class MetrologyReportConfiguration : IEntityTypeConfiguration<MetrologyReport>
{
    public void Configure(EntityTypeBuilder<MetrologyReport> builder)
    {
        builder.ToTable("MetrologyReports", "Compliance");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.PeriodicVerificationId)
            .IsRequired();

        builder.Property(r => r.DeviceId)
            .IsRequired();

        builder.Property(r => r.ReportDate)
            .IsRequired();

        builder.Property(r => r.Result)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(r => r.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(r => r.MeasurementData)
            .HasMaxLength(5000);

        builder.Property(r => r.Recommendations)
            .HasMaxLength(2000);

        builder.Property(r => r.CreatedByUserId)
            .IsRequired();

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        builder.HasIndex(r => r.PeriodicVerificationId)
            .IsUnique(); 

        builder.HasIndex(r => r.DeviceId);
        builder.HasIndex(r => r.Result);

        builder.Ignore(r => r.IsPassed);
    }
}
