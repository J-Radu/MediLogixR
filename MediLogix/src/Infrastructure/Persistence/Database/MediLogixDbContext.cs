using MediLogix.src.Infrastructure.Persistence.Interceptors;

namespace MediLogix.src.Infrastructure.Persistence.Database;


public class MediLogixDbContext : IdentityDbContext
{
    private readonly DomainEventDispatcherInterceptor _domainEventInterceptor;

    public MediLogixDbContext(
        DbContextOptions<MediLogixDbContext> options,
        DomainEventDispatcherInterceptor domainEventInterceptor)
        : base(options)
    {
        _domainEventInterceptor = domainEventInterceptor;
    }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(_domainEventInterceptor);
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MediLogixDbContext).Assembly);

        var moduleAssemblies = AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => a.FullName?.Contains("MediLogix") == true && a.FullName?.Contains("Modules") == true);

        foreach (var assembly in moduleAssemblies)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(assembly);
        }

        // Configurare relații cross-module
        ConfigureCrossModuleRelations(modelBuilder);
    }

    private void ConfigureCrossModuleRelations(ModelBuilder modelBuilder)
    {
        // Găsim tipurile necesare din assembly-urile încărcate
        var deviceType = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.FullName == "MediLogix.src.Modules.DeviceManagement.Core.Entities.Device");

        var employeeType = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.FullName == "MediLogix.src.Modules.EmployeeManagement.Core.Entities.Employee");

        var identityUserType = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.FullName == "Microsoft.AspNetCore.Identity.IdentityUser");

        // Relația Device -> Employee
        if (deviceType != null && employeeType != null)
        {
            modelBuilder.Entity(deviceType)
                .HasOne(employeeType)
                .WithMany()
                .HasForeignKey("EmployeeId")
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);
        }

        // Relația Employee -> AspNetUsers (IdentityUser)
        if (employeeType != null && identityUserType != null)
        {
            modelBuilder.Entity(employeeType)
                .HasOne(identityUserType)
                .WithMany()
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        }
    }
}
