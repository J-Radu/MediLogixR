using MediLogix.src.Modules.EmployeeManagement.Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediLogix.src.Modules.EmployeeManagement.Infrastructure.Persistence.Configurations;

public sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder
            .HasKey(e => e.Id);

        builder
            .Property(e => e.FirstName)
            .IsRequired()
            .HasMaxLength(50);

        builder
            .Property(e => e.LastName)
            .IsRequired()
            .HasMaxLength(50);

        builder
            .Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(100);

        builder
            .HasIndex(e => e.Email)
            .IsUnique();

        builder
            .Property(e => e.PhoneNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder
            .Property(e => e.Address)
            .IsRequired()
            .HasMaxLength(200);

        builder
            .Property(e => e.City)
            .IsRequired()
            .HasMaxLength(50);

        builder
            .Property(e => e.Age)
            .IsRequired();

        builder
            .Property(e => e.JobName)
            .IsRequired()
            .HasMaxLength(100);

        builder
            .Property(e => e.UserId)
            .IsRequired()
            .HasMaxLength(450);

        builder
            .HasMany(e => e.Activities)
            .WithOne(a => a.Employee)
            .HasForeignKey(a => a.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(e => e.DomainEvents);
    }
}
