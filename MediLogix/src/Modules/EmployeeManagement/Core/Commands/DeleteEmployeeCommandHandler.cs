using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.EmployeeManagement.Core.DomainEvents;
using MediLogix.src.Modules.EmployeeManagement.Core.Entities;
using MediLogix.src.Modules.EmployeeManagement.Core.IntegrationEvents;
using MediLogix.src.Shared.Events.EventBus;

namespace MediLogix.src.Modules.EmployeeManagement.Core.Commands;

public sealed class DeleteEmployeeCommandHandler : IRequestHandler<DeleteEmployeeCommand, bool>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;
    private readonly IEventBus _eventBus;
    private readonly ILogger<DeleteEmployeeCommandHandler> _logger;

    public DeleteEmployeeCommandHandler(
        IDbContextFactory<MediLogixDbContext> contextFactory,
        IEventBus eventBus,
        ILogger<DeleteEmployeeCommandHandler> logger)
    {
        _contextFactory = contextFactory;
        _eventBus = eventBus;
        _logger = logger;
    }

    public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var employee = await context.Set<Employee>()
            .FirstOrDefaultAsync(e => e.Id == request.EmployeeId, cancellationToken);

        if (employee == null)
        {
            _logger.LogWarning("Employee not found: {EmployeeId}", request.EmployeeId);
            return false;
        }

        var employeeId = employee.Id;
        var employeeEmail = employee.Email;
        employee.AddDomainEvent(new EmployeeDeletedDomainEvent(employeeId));

        context.Set<Employee>().Remove(employee);

        await context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Employee deleted: {EmployeeId}", employeeId);
        
        var integrationEvent = new EmployeeDeletedIntegrationEvent(employeeId, employeeEmail);

        await _eventBus.PublishAsync(integrationEvent, cancellationToken);

        return true;
    }
}
