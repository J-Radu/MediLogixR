using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace MediLogix.src.Modules.DeviceManagement;

public static class ModuleSetup
{
    public static IServiceCollection AddDeviceManagement(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(ModuleSetup).Assembly));

        return services;
    }
    
    public static IApplicationBuilder UseDeviceManagement(this IApplicationBuilder app)
    {
        return app;
    }
}
