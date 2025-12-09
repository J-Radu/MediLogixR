using FluentValidation;
using MediLogix.src.Modules.IdentityAccess.Core.Contracts;
using MediLogix.src.Modules.IdentityAccess.Infrastructure.Services;
using MediLogix.src.Shared.Events.EventBus;
using Microsoft.Extensions.DependencyInjection;

namespace MediLogix.src.Modules.IdentityAccess;

public static class ModuleSetup
{
    public static IServiceCollection AddIdentityAccess(this IServiceCollection services)
    {
        var assembly = typeof(ModuleSetup).Assembly;

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(assembly));

        services.AddValidatorsFromAssembly(assembly);

        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ITokenService, TokenService>();

        return services;
    }

    public static void UseIdentityAccess(this IServiceProvider serviceProvider)
    {
        var eventBus = serviceProvider.GetRequiredService<IEventBus>();
    }
}
