using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.IdentityAccess.Core.IntegrationEvents;

public record UserRegisteredIntegrationEvent : IntegrationEvent
{
    public Guid UserId { get; init; }
    public string Username { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;

    public UserRegisteredIntegrationEvent(
        Guid userId,
        string username,
        string email,
        string fullName)
    {
        UserId = userId;
        Username = username;
        Email = email;
        FullName = fullName;
    }
}
