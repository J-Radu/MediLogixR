using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.EmployeeManagement.Core.DomainEvents;


public record ActivityCompletedDomainEvent(
    Guid ActivityId,
    Guid EmployeeId,
    string EventName,
    bool IsSuccessful) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
