using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.EmployeeManagement.Core.DomainEvents;
using MediLogix.src.Modules.EmployeeManagement.Core.DTOs;
using MediLogix.src.Modules.EmployeeManagement.Core.Entities;
using MediLogix.src.Modules.EmployeeManagement.Core.IntegrationEvents;
using MediLogix.src.Shared.Events.EventBus;

namespace MediLogix.src.Modules.EmployeeManagement.Core.Commands;

public sealed class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, EmployeeDto?>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;
    private readonly IEventBus _eventBus;
    private readonly ILogger<UpdateEmployeeCommandHandler> _logger;

    public UpdateEmployeeCommandHandler(
        IDbContextFactory<MediLogixDbContext> contextFactory,
        IEventBus eventBus,
        ILogger<UpdateEmployeeCommandHandler> logger)
    {
        _contextFactory = contextFactory;
        _eventBus = eventBus;
        _logger = logger;
    }

    public async Task<EmployeeDto?> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var employee = await context.Set<Employee>()
            .FirstOrDefaultAsync(e => e.Id == request.EmployeeId, cancellationToken);

        if (employee == null)
        {
            _logger.LogWarning("Employee not found: {EmployeeId}", request.EmployeeId);
            return null;
        }

        employee.FirstName = request.FirstName;
        employee.LastName = request.LastName;
        employee.Email = request.Email;
        employee.PhoneNumber = request.PhoneNumber;
        employee.Address = request.Address;
        employee.City = request.City;
        employee.Age = request.Age;
        employee.JobName = request.JobName;

        employee.AddDomainEvent(new EmployeeUpdatedDomainEvent(
            employee.Id,
            employee.FullName,
            employee.Email));

        await context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Employee updated: {EmployeeId}", employee.Id);

        var integrationEvent = new EmployeeUpdatedIntegrationEvent(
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
