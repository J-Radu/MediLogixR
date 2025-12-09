using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.Compliance.Core.DomainEvents;

public record VerificationScheduledDomainEvent(
    Guid VerificationId,
    Guid DeviceId,
    DateTime ScheduledDate) : INotification, IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
