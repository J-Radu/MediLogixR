using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.EmployeeManagement.Core.Entities;
using MediLogix.src.Modules.EmployeeManagement.Core.IntegrationEvents;
using MediLogix.src.Shared.Events.EventBus;

namespace MediLogix.src.Modules.EmployeeManagement.Core.Commands;

public sealed class CompleteActivityCommandHandler : IRequestHandler<CompleteActivityCommand, bool>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;
    private readonly IEventBus _eventBus;

    public CompleteActivityCommandHandler(
        IDbContextFactory<MediLogixDbContext> contextFactory,
        IEventBus eventBus)
    {
        _contextFactory = contextFactory;
        _eventBus = eventBus;
    }

    public async Task<bool> Handle(CompleteActivityCommand request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var activity = await context.Set<Activity>()
            .FirstOrDefaultAsync(a => a.Id == request.ActivityId, cancellationToken);

        if (activity == null)
            return false;

        activity.IsCompleted = true;
        activity.IsSuccessful = request.IsSuccessful;
        if (!string.IsNullOrEmpty(request.Notes))
        {
            activity.Notes = request.Notes;
        }

        await context.SaveChangesAsync(cancellationToken);

        var integrationEvent = new ActivityCompletedIntegrationEvent(
            activity.Id,
            activity.EmployeeId,
            activity.EventName,
            activity.IsSuccessful,
            DateTime.UtcNow);

        await _eventBus.PublishAsync(integrationEvent, cancellationToken);

        return true;
    }
}
