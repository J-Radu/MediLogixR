using MediLogix.src.Modules.DeviceManagement.Core.DomainEvents;

namespace MediLogix.src.Modules.DeviceManagement.Core.EventHandlers.Domain;

public class DeviceCreatedDomainEventHandler : INotificationHandler<DeviceCreatedDomainEvent>
{
    private readonly ILogger<DeviceCreatedDomainEventHandler> _logger;

    public DeviceCreatedDomainEventHandler(ILogger<DeviceCreatedDomainEventHandler> logger)
    {
        _logger = logger;
    }

    public async Task Handle(DeviceCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Domain Event: Device {DeviceId} '{DeviceName}' created internally at {Timestamp}",
            notification.DeviceId,
            notification.DeviceName,
            notification.OccurredOn);
        
        await Task.CompletedTask;
    }
}
