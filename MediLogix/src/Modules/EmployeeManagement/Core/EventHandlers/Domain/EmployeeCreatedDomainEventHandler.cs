using MediLogix.src.Modules.EmployeeManagement.Core.DomainEvents;

namespace MediLogix.src.Modules.EmployeeManagement.Core.EventHandlers.Domain;

public class EmployeeCreatedDomainEventHandler : INotificationHandler<EmployeeCreatedDomainEvent>
{
    private readonly ILogger<EmployeeCreatedDomainEventHandler> _logger;

    public EmployeeCreatedDomainEventHandler(ILogger<EmployeeCreatedDomainEventHandler> logger)
    {
        _logger = logger;
    }

    public async Task Handle(EmployeeCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Domain Event: Employee {EmployeeId} '{FullName}' created internally at {Timestamp}",
            notification.EmployeeId,
            notification.FullName,
            notification.OccurredOn);

        await Task.CompletedTask;
    }
}
