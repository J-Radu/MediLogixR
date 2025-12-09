using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.Compliance.Core.DomainEvents;
using MediLogix.src.Modules.Compliance.Core.Entities;
using MediLogix.src.Modules.Compliance.Core.IntegrationEvents;
using MediLogix.src.Shared.Events.EventBus;

namespace MediLogix.src.Modules.Compliance.Core.Commands;

public sealed class CompleteVerificationCommandHandler : IRequestHandler<CompleteVerificationCommand, bool>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;
    private readonly IEventBus _eventBus;
    private readonly ILogger<CompleteVerificationCommandHandler> _logger;

    public CompleteVerificationCommandHandler(
        IDbContextFactory<MediLogixDbContext> contextFactory,
        IEventBus eventBus,
        ILogger<CompleteVerificationCommandHandler> logger)
    {
        _contextFactory = contextFactory;
        _eventBus = eventBus;
        _logger = logger;
    }

    public async Task<bool> Handle(CompleteVerificationCommand request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var verification = await context.Set<PeriodicVerification>()
            .FirstOrDefaultAsync(v => v.Id == request.VerificationId, cancellationToken);

        if (verification == null)
        {
            _logger.LogWarning("Verification not found: {VerificationId}", request.VerificationId);
            return false;
        }

        verification.Status = VerificationStatus.Completed;
        verification.CompletedDate = DateTime.UtcNow;
        verification.PerformedByUserId = request.PerformedByUserId;

        if (!string.IsNullOrEmpty(request.Notes))
        {
            verification.Notes = request.Notes;
        }

        verification.AddDomainEvent(new VerificationCompletedDomainEvent(
            verification.Id,
            verification.DeviceId,
            verification.CompletedDate.Value));

        await context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Verification {VerificationId} completed by user {UserId}",
            verification.Id, request.PerformedByUserId);

        var integrationEvent = new VerificationCompletedIntegrationEvent(
            verification.Id,
            verification.DeviceId,
            verification.CompletedDate.Value);

        await _eventBus.PublishAsync(integrationEvent, cancellationToken);

        return true;
    }
}
