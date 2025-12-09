using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.IdentityAccess.Core.IntegrationEvents;

public record UserDeletedIntegrationEvent : IntegrationEvent
{
    public Guid UserId { get; init; }
    public string Username { get; init; } = string.Empty;

    public UserDeletedIntegrationEvent(Guid userId, string username)
    {
        UserId = userId;
        Username = username;
    }
}
