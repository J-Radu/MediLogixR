using MediLogix.src.Modules.EmployeeManagement.Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediLogix.src.Modules.EmployeeManagement.Infrastructure.Persistence.Configurations;

public sealed class ActivityConfiguration : IEntityTypeConfiguration<Activity>
{
    public void Configure(EntityTypeBuilder<Activity> builder)
    {
        builder
            .HasKey(e => e.Id);

        builder
            .Property(e => e.EmployeeId)
            .IsRequired();

        builder
            .Property(e => e.EventDate)
            .IsRequired();

        builder
            .Property(e => e.EventName)
            .IsRequired()
            .HasMaxLength(100);

        builder
            .Property(e => e.IsCompleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder
            .Property(e => e.IsSuccessful)
            .IsRequired()
            .HasDefaultValue(false);

        builder
            .Property(e => e.Notes)
            .HasMaxLength(500);
    }
}
