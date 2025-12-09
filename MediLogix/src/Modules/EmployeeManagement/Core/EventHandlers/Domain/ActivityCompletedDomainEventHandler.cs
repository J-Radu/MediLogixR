using MediLogix.src.Modules.EmployeeManagement.Core.DomainEvents;

namespace MediLogix.src.Modules.EmployeeManagement.Core.EventHandlers.Domain;

public class ActivityCompletedDomainEventHandler : INotificationHandler<ActivityCompletedDomainEvent>
{
    private readonly ILogger<ActivityCompletedDomainEventHandler> _logger;

    public ActivityCompletedDomainEventHandler(ILogger<ActivityCompletedDomainEventHandler> logger)
    {
        _logger = logger;
    }

    public async Task Handle(ActivityCompletedDomainEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Domain Event: Activity {ActivityId} '{EventName}' completed by Employee {EmployeeId} - Success: {IsSuccessful}",
            notification.ActivityId,
            notification.EventName,
            notification.EmployeeId,
            notification.IsSuccessful);

        await Task.CompletedTask;
    }
}
