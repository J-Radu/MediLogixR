using MediLogix.src.Modules.Audit.Core.EventHandlers.Integration;
using MediLogix.src.Modules.Compliance.Core.IntegrationEvents;
using MediLogix.src.Modules.DeviceManagement.Core.IntegrationEvents;
using MediLogix.src.Modules.EmployeeManagement.Core.IntegrationEvents;
using MediLogix.src.Modules.IdentityAccess.Core.IntegrationEvents;
using MediLogix.src.Shared.Events.EventBus;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace MediLogix.src.Modules.Audit;

public static class ModuleSetup
{
    public static IServiceCollection AddAudit(this IServiceCollection services)
    {
        var assembly = typeof(ModuleSetup).Assembly;

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(assembly));
        
        services.AddScoped<UniversalIntegrationEventHandler<DeviceCreatedIntegrationEvent>>();
        services.AddScoped<UniversalIntegrationEventHandler<DeviceDeletedIntegrationEvent>>();

        services.AddScoped<UniversalIntegrationEventHandler<EmployeeCreatedIntegrationEvent>>();
        services.AddScoped<UniversalIntegrationEventHandler<EmployeeUpdatedIntegrationEvent>>();
        services.AddScoped<UniversalIntegrationEventHandler<EmployeeDeletedIntegrationEvent>>();
        services.AddScoped<UniversalIntegrationEventHandler<ActivityCompletedIntegrationEvent>>();

        services.AddScoped<UniversalIntegrationEventHandler<UserRegisteredIntegrationEvent>>();
        services.AddScoped<UniversalIntegrationEventHandler<UserDeletedIntegrationEvent>>();

        services.AddScoped<UniversalIntegrationEventHandler<VerificationScheduledIntegrationEvent>>();
        services.AddScoped<UniversalIntegrationEventHandler<VerificationCompletedIntegrationEvent>>();

        return services;
    }
    
    public static IApplicationBuilder UseAudit(this IApplicationBuilder app)
    {
        var eventBus = app.ApplicationServices.GetRequiredService<IEventBus>();

        eventBus.Subscribe<DeviceCreatedIntegrationEvent,
            UniversalIntegrationEventHandler<DeviceCreatedIntegrationEvent>>();

        eventBus.Subscribe<DeviceDeletedIntegrationEvent,
            UniversalIntegrationEventHandler<DeviceDeletedIntegrationEvent>>();

        eventBus.Subscribe<EmployeeCreatedIntegrationEvent,
            UniversalIntegrationEventHandler<EmployeeCreatedIntegrationEvent>>();

        eventBus.Subscribe<EmployeeUpdatedIntegrationEvent,
            UniversalIntegrationEventHandler<EmployeeUpdatedIntegrationEvent>>();

        eventBus.Subscribe<EmployeeDeletedIntegrationEvent,
            UniversalIntegrationEventHandler<EmployeeDeletedIntegrationEvent>>();

        eventBus.Subscribe<ActivityCompletedIntegrationEvent,
            UniversalIntegrationEventHandler<ActivityCompletedIntegrationEvent>>();

        eventBus.Subscribe<UserRegisteredIntegrationEvent,
            UniversalIntegrationEventHandler<UserRegisteredIntegrationEvent>>();

        eventBus.Subscribe<UserDeletedIntegrationEvent,
            UniversalIntegrationEventHandler<UserDeletedIntegrationEvent>>();

        eventBus.Subscribe<VerificationScheduledIntegrationEvent,
            UniversalIntegrationEventHandler<VerificationScheduledIntegrationEvent>>();

        eventBus.Subscribe<VerificationCompletedIntegrationEvent,
            UniversalIntegrationEventHandler<VerificationCompletedIntegrationEvent>>();

        return app;
    }
}
