using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.Compliance.Core.DomainEvents;
using MediLogix.src.Modules.Compliance.Core.DTOs;
using MediLogix.src.Modules.Compliance.Core.Entities;
using MediLogix.src.Modules.Compliance.Core.IntegrationEvents;
using MediLogix.src.Shared.Events.EventBus;

namespace MediLogix.src.Modules.Compliance.Core.Commands;

public sealed class ScheduleVerificationCommandHandler : IRequestHandler<ScheduleVerificationCommand, PeriodicVerificationDto>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;
    private readonly IEventBus _eventBus;
    private readonly ILogger<ScheduleVerificationCommandHandler> _logger;

    public ScheduleVerificationCommandHandler(
        IDbContextFactory<MediLogixDbContext> contextFactory,
        IEventBus eventBus,
        ILogger<ScheduleVerificationCommandHandler> logger)
    {
        _contextFactory = contextFactory;
        _eventBus = eventBus;
        _logger = logger;
    }

    public async Task<PeriodicVerificationDto> Handle(ScheduleVerificationCommand request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var verification = new PeriodicVerification
        {
            Id = Guid.NewGuid(),
            DeviceId = request.DeviceId,
            ScheduledDate = request.ScheduledDate,
            Status = VerificationStatus.Scheduled,
            Notes = request.Notes,
            CreatedAt = DateTime.UtcNow
        };

        verification.AddDomainEvent(new VerificationScheduledDomainEvent(
            verification.Id,
            verification.DeviceId,
            verification.ScheduledDate));

        await context.Set<PeriodicVerification>().AddAsync(verification, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Verification scheduled for device {DeviceId} on {ScheduledDate}",
            verification.DeviceId, verification.ScheduledDate);

        var integrationEvent = new VerificationScheduledIntegrationEvent(
            verification.Id,
            verification.DeviceId,
            verification.ScheduledDate);

        await _eventBus.PublishAsync(integrationEvent, cancellationToken);

        return new PeriodicVerificationDto
        {
            Id = verification.Id,
            DeviceId = verification.DeviceId,
            ScheduledDate = verification.ScheduledDate,
            CompletedDate = verification.CompletedDate,
            Status = verification.Status,
            StatusText = verification.Status.ToString(),
            Notes = verification.Notes,
            PerformedByUserId = verification.PerformedByUserId,
            CreatedAt = verification.CreatedAt,
            IsOverdue = verification.IsOverdue,
            IsCompleted = verification.IsCompleted
        };
    }
}
