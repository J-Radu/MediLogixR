using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Infrastructure.Persistence.Interceptors;
using MediLogix.src.Shared.Events;
using MediLogix.src.Shared.Events.EventBus;

namespace MediLogix.src.Infrastructure;


public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<DomainEventDispatcher>();
        services.AddSingleton<DomainEventDispatcherInterceptor>();

        services.AddDbContextFactory<MediLogixDbContext>((serviceProvider, options) =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            var interceptor = serviceProvider.GetRequiredService<DomainEventDispatcherInterceptor>();

            options.UseNpgsql(connectionString);
            options.AddInterceptors(interceptor);
        });

        return services;
    }
    
    public static IServiceCollection AddEventBus(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var rabbitMqConfig = configuration.GetSection("RabbitMQ");

        services.AddSingleton<IEventBus>(sp =>
        {
            var logger = sp.GetRequiredService<ILogger<RabbitMqEventBus>>();

            return new RabbitMqEventBus(
                hostname: rabbitMqConfig["Host"] ?? "localhost",
                port: int.Parse(rabbitMqConfig["Port"] ?? "5672"),
                username: rabbitMqConfig["Username"] ?? "guest",
                password: rabbitMqConfig["Password"] ?? "guest",
                exchangeName: rabbitMqConfig["ExchangeName"] ?? "medilogix_events",
                serviceProvider: sp,
                logger: logger
            );
        });

        return services;
    }
}
