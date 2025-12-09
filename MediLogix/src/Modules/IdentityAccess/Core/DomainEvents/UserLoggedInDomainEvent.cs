using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.IdentityAccess.Core.DomainEvents;

public record UserLoggedInDomainEvent(Guid UserId, string Username) : INotification, IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
