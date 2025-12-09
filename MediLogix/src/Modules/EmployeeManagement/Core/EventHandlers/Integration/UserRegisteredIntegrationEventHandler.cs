using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.EmployeeManagement.Core.Entities;
using MediLogix.src.Shared.Events;
using MediLogix.src.Shared.IntegrationEvents;

namespace MediLogix.src.Modules.EmployeeManagement.Core.EventHandlers.Integration;

public class UserRegisteredIntegrationEventHandler : IIntegrationEventHandler<UserRegisteredIntegrationEvent>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;
    private readonly ILogger<UserRegisteredIntegrationEventHandler> _logger;

    public UserRegisteredIntegrationEventHandler(
        IDbContextFactory<MediLogixDbContext> contextFactory,
        ILogger<UserRegisteredIntegrationEventHandler> logger)
    {
        _contextFactory = contextFactory;
        _logger = logger;
    }

    public async Task Handle(UserRegisteredIntegrationEvent @event, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Integration Event Received: User {UserId} '{Username}' registered. Creating Employee profile...",
            @event.UserId,
            @event.Username);

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var existingEmployee = await context.Set<Employee>()
            .FirstOrDefaultAsync(e => e.UserId == @event.UserId.ToString(), cancellationToken);

        if (existingEmployee != null)
        {
            _logger.LogWarning(
                "Employee profile already exists for User {UserId}. Skipping creation.",
                @event.UserId);
            return;
        }

        var nameParts = (@event.FullName ?? string.Empty).Split(' ', 2);
        var firstName = nameParts.Length > 0 ? nameParts[0] : "Unknown";
        var lastName = nameParts.Length > 1 ? nameParts[1] : "Unknown";

        var employee = new Employee
        {
            Id = Guid.NewGuid(),
            UserId = @event.UserId.ToString(),
            FirstName = firstName,
            LastName = lastName,
            Email = @event.Email,
            PhoneNumber = string.Empty, 
            Address = string.Empty,     
            City = string.Empty,         
            Age = 0,                     
            JobName = "Not Assigned"     
        };

        await context.Set<Employee>().AddAsync(employee, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Employee profile created successfully for User {UserId} with Employee ID {EmployeeId}",
            @event.UserId,
            employee.Id);
    }
}
