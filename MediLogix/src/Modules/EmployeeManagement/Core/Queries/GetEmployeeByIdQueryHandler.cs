using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.EmployeeManagement.Core.DTOs;
using MediLogix.src.Modules.EmployeeManagement.Core.Entities;

namespace MediLogix.src.Modules.EmployeeManagement.Core.Queries;

public sealed class GetEmployeeByIdQueryHandler : IRequestHandler<GetEmployeeByIdQuery, EmployeeDto?>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;

    public GetEmployeeByIdQueryHandler(IDbContextFactory<MediLogixDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<EmployeeDto?> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var employee = await context.Set<Employee>()
            .Include(e => e.Activities)
            .FirstOrDefaultAsync(e => e.Id == request.EmployeeId, cancellationToken);

        if (employee == null)
            return null;

        return new EmployeeDto
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            PhoneNumber = employee.PhoneNumber,
            Address = employee.Address,
            City = employee.City,
            Age = employee.Age,
            JobName = employee.JobName,
            UserId = employee.UserId,
            FullName = employee.FullName,
            Activities = employee.Activities?.Select(a => new ActivityDto
            {
                Id = a.Id,
                EmployeeId = a.EmployeeId,
                EventDate = a.EventDate,
                EventName = a.EventName,
                IsCompleted = a.IsCompleted,
                IsSuccessful = a.IsSuccessful,
                Notes = a.Notes
            }).ToList()
        };
    }
}
