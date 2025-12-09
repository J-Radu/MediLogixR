using MediLogix.src.Modules.IdentityAccess.Core.DomainEvents;

namespace MediLogix.src.Modules.IdentityAccess.Core.EventHandlers.Domain;

public class UserRegisteredDomainEventHandler : INotificationHandler<UserRegisteredDomainEvent>
{
    private readonly ILogger<UserRegisteredDomainEventHandler> _logger;

    public UserRegisteredDomainEventHandler(ILogger<UserRegisteredDomainEventHandler> logger)
    {
        _logger = logger;
    }

    public async Task Handle(UserRegisteredDomainEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Domain Event: User {Username} (ID: {UserId}) registered at {OccurredOn}",
            notification.Username,
            notification.UserId,
            notification.OccurredOn);
        
        await Task.CompletedTask;
    }
}
