using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.DeviceManagement.Core.DomainEvents;

public record DeviceClonedDomainEvent(
    Guid ClonedDeviceId,
    Guid SourceDeviceId,
    string DeviceName) : IDomainEvent, INotification
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
