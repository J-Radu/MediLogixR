using FluentValidation;
using MediLogix.src.Modules.Compliance.Core.EventHandlers.Integration;
using MediLogix.src.Modules.DeviceManagement.Core.IntegrationEvents;
using MediLogix.src.Shared.Events.EventBus;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace MediLogix.src.Modules.Compliance;

public static class ModuleSetup
{

    public static IServiceCollection AddCompliance(this IServiceCollection services)
    {
        var assembly = typeof(ModuleSetup).Assembly;

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(assembly));

        services.AddValidatorsFromAssembly(assembly);
        services.AddScoped<DeviceCreatedIntegrationEventHandler>();

        return services;
    }
    
    public static IApplicationBuilder UseCompliance(this IApplicationBuilder app)
    {
        var eventBus = app.ApplicationServices.GetRequiredService<IEventBus>();

        eventBus.Subscribe<DeviceCreatedIntegrationEvent, DeviceCreatedIntegrationEventHandler>();

        return app;
    }
}
