using MediLogix.src.Infrastructure.Persistence.Interceptors;
using MediLogix.src.Shared.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace MediLogix.src.Infrastructure.Persistence.Database;

public class MediLogixDbContextFactory : IDesignTimeDbContextFactory<MediLogixDbContext>
{
    public MediLogixDbContext CreateDbContext(string[] args)
    {
        // Try to find appsettings.json in various locations
        var basePath = Directory.GetCurrentDirectory();
        var appsettingsPath = Path.Combine(basePath, "appsettings.json");

        if (!File.Exists(appsettingsPath))
        {
            // Try in WebApi directory
            basePath = Path.Combine(Directory.GetCurrentDirectory(), "..", "WebApi");
            appsettingsPath = Path.Combine(basePath, "appsettings.json");
        }

        if (!File.Exists(appsettingsPath))
        {
            // Try absolute path to WebApi
            basePath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "src", "WebApi"));
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<MediLogixDbContext>();
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        optionsBuilder.UseNpgsql(connectionString);

        // Load module assemblies explicitly for design time
        LoadModuleAssemblies();

        // Create a dummy interceptor for design time
        var serviceProvider = new ServiceCollection()
            .AddSingleton<DomainEventDispatcher>(sp =>
                new DomainEventDispatcher(sp))
            .AddSingleton<DomainEventDispatcherInterceptor>()
            .BuildServiceProvider();

        var interceptor = serviceProvider.GetRequiredService<DomainEventDispatcherInterceptor>();

        return new MediLogixDbContext(optionsBuilder.Options, interceptor);
    }

    private void LoadModuleAssemblies()
    {
        // Try to find assemblies in multiple locations
        var searchPaths = new[]
        {
            AppDomain.CurrentDomain.BaseDirectory, // Current directory
            Path.Combine(Directory.GetCurrentDirectory(), "bin", "Debug", "net8.0"), // WebApi bin
            Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "WebApi", "bin", "Debug", "net8.0"))
        };

        var moduleAssemblyNames = new[]
        {
            "MediLogix.src.Modules.DeviceManagement.dll",
            "MediLogix.src.Modules.EmployeeManagement.dll",
            "MediLogix.src.Modules.IdentityAccess.dll",
            "MediLogix.src.Modules.Compliance.dll",
            "MediLogix.src.Modules.Audit.dll"
        };

        foreach (var assemblyName in moduleAssemblyNames)
        {
            foreach (var searchPath in searchPaths)
            {
                var assemblyPath = Path.Combine(searchPath, assemblyName);
                if (File.Exists(assemblyPath))
                {
                    try
                    {
                        Assembly.LoadFrom(assemblyPath);
                        break;
                    }
                    catch
                    {
                        // Try next path
                    }
                }
            }
        }
    }
}
