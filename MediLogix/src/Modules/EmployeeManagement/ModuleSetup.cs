using FluentValidation;
using MediLogix.src.Modules.DeviceManagement.Core.IntegrationEvents;
using MediLogix.src.Modules.EmployeeManagement.Core.EventHandlers.Integration;
using MediLogix.src.Shared.Events.EventBus;
using MediLogix.src.Shared.IntegrationEvents;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace MediLogix.src.Modules.EmployeeManagement;

public static class ModuleSetup
{
    public static IServiceCollection AddEmployeeManagement(this IServiceCollection services)
    {
        var assembly = typeof(ModuleSetup).Assembly;

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(assembly));

        services.AddValidatorsFromAssembly(assembly);
        services.AddScoped<DeviceCreatedIntegrationEventHandler>();
        services.AddScoped<UserRegisteredIntegrationEventHandler>();

        return services;
    }
    
    public static IApplicationBuilder UseEmployeeManagement(this IApplicationBuilder app)
    {
        var eventBus = app.ApplicationServices.GetRequiredService<IEventBus>();

        eventBus.Subscribe<DeviceCreatedIntegrationEvent, DeviceCreatedIntegrationEventHandler>();
        eventBus.Subscribe<UserRegisteredIntegrationEvent, UserRegisteredIntegrationEventHandler>();

        return app;
    }
}
