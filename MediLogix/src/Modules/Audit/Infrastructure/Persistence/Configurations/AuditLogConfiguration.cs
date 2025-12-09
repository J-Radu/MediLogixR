using MediLogix.src.Modules.Audit.Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediLogix.src.Modules.Audit.Infrastructure.Persistence.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs", "Audit");

        builder.HasKey(log => log.Id);

        builder.Property(log => log.EventType)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(log => log.EventData)
            .IsRequired()
            .HasColumnType("text"); 

        builder.Property(log => log.SourceModule)
            .HasMaxLength(100);

        builder.Property(log => log.EntityType)
            .HasMaxLength(100);

        builder.Property(log => log.Action)
            .HasMaxLength(50);

        builder.Property(log => log.Timestamp)
            .IsRequired();

        builder.Property(log => log.IpAddress)
            .HasMaxLength(50);

        builder.Property(log => log.UserAgent)
            .HasMaxLength(500);

        builder.HasIndex(log => log.EventType);
        builder.HasIndex(log => log.SourceModule);
        builder.HasIndex(log => log.UserId);
        builder.HasIndex(log => log.EntityId);
        builder.HasIndex(log => log.Timestamp);

        builder.HasIndex(log => new { log.SourceModule, log.Timestamp });
        builder.HasIndex(log => new { log.EntityId, log.Timestamp });
    }
}
