using MediLogix.src.Modules.Compliance.Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediLogix.src.Modules.Compliance.Infrastructure.Persistence.Configurations;

public class PeriodicVerificationConfiguration : IEntityTypeConfiguration<PeriodicVerification>
{
    public void Configure(EntityTypeBuilder<PeriodicVerification> builder)
    {
        builder.ToTable("PeriodicVerifications", "Compliance");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.DeviceId)
            .IsRequired();

        builder.Property(v => v.ScheduledDate)
            .IsRequired();

        builder.Property(v => v.Status)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(v => v.Notes)
            .HasMaxLength(1000);

        builder.Property(v => v.CreatedAt)
            .IsRequired();

        builder.HasIndex(v => v.DeviceId);
        builder.HasIndex(v => v.ScheduledDate);
        builder.HasIndex(v => v.Status);

        builder.HasOne(v => v.MetrologyReport)
            .WithOne(r => r.PeriodicVerification)
            .HasForeignKey<MetrologyReport>(r => r.PeriodicVerificationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(v => v.IsOverdue);
        builder.Ignore(v => v.IsCompleted);

        builder.Ignore(v => v.DomainEvents);
    }
}
