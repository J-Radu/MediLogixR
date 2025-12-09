using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.EmployeeManagement.Core.DomainEvents;


public record EmployeeCreatedDomainEvent(Guid EmployeeId, string FullName, string Email) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
