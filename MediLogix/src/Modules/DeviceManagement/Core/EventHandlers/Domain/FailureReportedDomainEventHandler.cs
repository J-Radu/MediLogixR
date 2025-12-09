using MediLogix.src.Modules.DeviceManagement.Core.DomainEvents;

namespace MediLogix.src.Modules.DeviceManagement.Core.EventHandlers.Domain;

public class FailureReportedDomainEventHandler : INotificationHandler<FailureReportedDomainEvent>
{
    private readonly ILogger<FailureReportedDomainEventHandler> _logger;

    public FailureReportedDomainEventHandler(ILogger<FailureReportedDomainEventHandler> logger)
    {
        _logger = logger;
    }

    public async Task Handle(FailureReportedDomainEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogWarning(
            "Domain Event: Failure reported for Device {DeviceId} - Type: {FailureType} at {Timestamp}",
            notification.DeviceId,
            notification.FailureType,
            notification.OccurredOn);

        await Task.CompletedTask;
    }
}
