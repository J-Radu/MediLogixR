using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.EmployeeManagement.Core.DTOs;
using MediLogix.src.Modules.EmployeeManagement.Core.Entities;

namespace MediLogix.src.Modules.EmployeeManagement.Core.Queries;

public sealed class GetAllEmployeesQueryHandler : IRequestHandler<GetAllEmployeesQuery, List<EmployeeDto>>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;

    public GetAllEmployeesQueryHandler(IDbContextFactory<MediLogixDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<EmployeeDto>> Handle(GetAllEmployeesQuery request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var employees = await context.Set<Employee>()
            .Include(e => e.Activities)
            .ToListAsync(cancellationToken);

        return employees.Select(e => new EmployeeDto
        {
            Id = e.Id,
            FirstName = e.FirstName,
            LastName = e.LastName,
            Email = e.Email,
            PhoneNumber = e.PhoneNumber,
            Address = e.Address,
            City = e.City,
            Age = e.Age,
            JobName = e.JobName,
            UserId = e.UserId,
            FullName = e.FullName,
            Activities = e.Activities?.Select(a => new ActivityDto
            {
                Id = a.Id,
                EmployeeId = a.EmployeeId,
                EventDate = a.EventDate,
                EventName = a.EventName,
                IsCompleted = a.IsCompleted,
                IsSuccessful = a.IsSuccessful,
                Notes = a.Notes
            }).ToList()
        }).ToList();
    }
}
