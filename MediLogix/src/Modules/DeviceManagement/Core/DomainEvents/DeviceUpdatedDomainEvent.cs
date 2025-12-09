using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.DeviceManagement.Core.DomainEvents;

public record DeviceUpdatedDomainEvent(Guid DeviceId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
