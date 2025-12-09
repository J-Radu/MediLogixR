using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.Compliance.Core.Entities;
using MediLogix.src.Modules.DeviceManagement.Core.IntegrationEvents;
using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.Compliance.Core.EventHandlers.Integration;


public class DeviceCreatedIntegrationEventHandler : IIntegrationEventHandler<DeviceCreatedIntegrationEvent>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;
    private readonly ILogger<DeviceCreatedIntegrationEventHandler> _logger;

    public DeviceCreatedIntegrationEventHandler(
        IDbContextFactory<MediLogixDbContext> contextFactory,
        ILogger<DeviceCreatedIntegrationEventHandler> logger)
    {
        _contextFactory = contextFactory;
        _logger = logger;
    }

    public async Task Handle(DeviceCreatedIntegrationEvent @event, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Integration Event Received: Device {DeviceId} '{DeviceName}' created, auto-scheduling verification",
            @event.DeviceId,
            @event.DeviceName);

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var scheduledDate = DateTime.UtcNow.AddMonths(6);

        var verification = new PeriodicVerification
        {
            Id = Guid.NewGuid(),
            DeviceId = @event.DeviceId,
            ScheduledDate = scheduledDate,
            Status = VerificationStatus.Scheduled,
            Notes = $"Auto-scheduled verification for newly created device '{@event.DeviceName}'",
            CreatedAt = DateTime.UtcNow
        };

        await context.Set<PeriodicVerification>().AddAsync(verification, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Verification auto-scheduled for device {DeviceId} on {ScheduledDate}",
            @event.DeviceId,
            scheduledDate);
    }
}
