using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.Compliance.Core.DomainEvents;

public record VerificationCompletedDomainEvent(
    Guid VerificationId,
    Guid DeviceId,
    DateTime CompletedDate) : INotification, IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
