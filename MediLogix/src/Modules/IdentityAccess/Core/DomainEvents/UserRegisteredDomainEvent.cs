using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.IdentityAccess.Core.DomainEvents;

public record UserRegisteredDomainEvent(Guid UserId, string Username, string Email) : INotification, IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
