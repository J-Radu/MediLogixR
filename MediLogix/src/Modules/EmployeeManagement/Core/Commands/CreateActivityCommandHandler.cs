using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.EmployeeManagement.Core.DTOs;
using MediLogix.src.Modules.EmployeeManagement.Core.Entities;

namespace MediLogix.src.Modules.EmployeeManagement.Core.Commands;

public sealed class CreateActivityCommandHandler : IRequestHandler<CreateActivityCommand, ActivityDto>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;

    public CreateActivityCommandHandler(IDbContextFactory<MediLogixDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<ActivityDto> Handle(CreateActivityCommand request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var activity = new Activity
        {
            Id = Guid.NewGuid(),
            EmployeeId = request.EmployeeId,
            EventDate = request.EventDate,
            EventName = request.EventName,
            IsCompleted = false,
            IsSuccessful = false,
            Notes = request.Notes
        };

        await context.Set<Activity>().AddAsync(activity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return new ActivityDto
        {
            Id = activity.Id,
            EmployeeId = activity.EmployeeId,
            EventDate = activity.EventDate,
            EventName = activity.EventName,
            IsCompleted = activity.IsCompleted,
            IsSuccessful = activity.IsSuccessful,
            Notes = activity.Notes
        };
    }
}
