using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.EmployeeManagement.Core.DomainEvents;
using MediLogix.src.Modules.EmployeeManagement.Core.DTOs;
using MediLogix.src.Modules.EmployeeManagement.Core.Entities;
using MediLogix.src.Modules.EmployeeManagement.Core.IntegrationEvents;
using MediLogix.src.Shared.Events.EventBus;

namespace MediLogix.src.Modules.EmployeeManagement.Core.Commands;

public sealed class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, EmployeeDto>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;
    private readonly IEventBus _eventBus;

    public CreateEmployeeCommandHandler(
        IDbContextFactory<MediLogixDbContext> contextFactory,
        IEventBus eventBus)
    {
        _contextFactory = contextFactory;
        _eventBus = eventBus;
    }

    public async Task<EmployeeDto> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var employee = new Employee
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            Address = request.Address,
            City = request.City,
            Age = request.Age,
            JobName = request.JobName,
            UserId = request.UserId
        };

        employee.AddDomainEvent(new EmployeeCreatedDomainEvent(
            employee.Id,
            employee.FullName,
            employee.Email));

        await context.Set<Employee>().AddAsync(employee, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        var integrationEvent = new EmployeeCreatedIntegrationEvent(
            employee.Id,
            employee.FirstName,
            employee.LastName,
            employee.Email,
            employee.JobName);

        await _eventBus.PublishAsync(integrationEvent, cancellationToken);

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
            FullName = employee.FullName
        };
    }
}
