using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.DeviceManagement.Core.DomainEvents;

public record FailureReportedDomainEvent(Guid DeviceId, Guid FailureId, string FailureType) : IDomainEvent, INotification
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
