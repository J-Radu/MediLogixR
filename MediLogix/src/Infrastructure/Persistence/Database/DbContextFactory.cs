using MediLogix.src.Infrastructure.Persistence.Interceptors;
using MediLogix.src.Shared.Events;
using Microsoft.EntityFrameworkCore.Design;

namespace MediLogix.src.Infrastructure.Persistence.Database;


public class DbContextFactory : IDesignTimeDbContextFactory<MediLogixDbContext>
{
    public MediLogixDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<MediLogixDbContext>();
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        optionsBuilder.UseNpgsql(connectionString);

        var serviceProvider = new ServiceCollection()
            .AddScoped<DomainEventDispatcher>()
            .BuildServiceProvider();

        var dispatcher = new DomainEventDispatcher(serviceProvider);
        var interceptor = new DomainEventDispatcherInterceptor(dispatcher);

        return new MediLogixDbContext(optionsBuilder.Options, interceptor);
    }
}

file class ServiceCollection : List<ServiceDescriptor>
{
    public ServiceCollection AddScoped<TService>() where TService : class
    {
        Add(new ServiceDescriptor(typeof(TService), typeof(TService), ServiceLifetime.Scoped));
        return this;
    }

    public IServiceProvider BuildServiceProvider()
    {
        return new ServiceProvider(this);
    }
}

file class ServiceProvider : IServiceProvider
{
    private readonly Dictionary<Type, object> _services = new();

    public ServiceProvider(IEnumerable<ServiceDescriptor> descriptors)
    {
        foreach (var descriptor in descriptors)
        {
            if (descriptor.ServiceType == typeof(DomainEventDispatcher))
            {
                _services[descriptor.ServiceType] = new DomainEventDispatcher(this);
            }
        }
    }

    public object? GetService(Type serviceType)
    {
        _services.TryGetValue(serviceType, out var service);
        return service;
    }
}

file class ServiceDescriptor
{
    public Type ServiceType { get; }
    public Type ImplementationType { get; }
    public ServiceLifetime Lifetime { get; }

    public ServiceDescriptor(Type serviceType, Type implementationType, ServiceLifetime lifetime)
    {
        ServiceType = serviceType;
        ImplementationType = implementationType;
        Lifetime = lifetime;
    }
}

file enum ServiceLifetime
{
    Scoped
}
