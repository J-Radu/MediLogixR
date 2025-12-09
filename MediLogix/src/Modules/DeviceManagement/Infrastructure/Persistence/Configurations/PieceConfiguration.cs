using MediLogix.src.Modules.DeviceManagement.Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediLogix.src.Modules.DeviceManagement.Infrastructure.Persistence.Configurations;

public sealed class PieceConfiguration : IEntityTypeConfiguration<Piece>
{
    public void Configure(EntityTypeBuilder<Piece> builder)
    {
        builder
            .HasKey(e => e.Id);

        builder
            .Property(e => e.DeviceId)
            .IsRequired();

        builder
            .Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder
            .Property(e => e.Price)
            .IsRequired();

        builder
            .Property(e => e.AcquisitionDate)
            .IsRequired();
    }
}
