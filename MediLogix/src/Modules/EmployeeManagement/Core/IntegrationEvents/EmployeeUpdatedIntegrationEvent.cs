using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.EmployeeManagement.Core.IntegrationEvents;

public record EmployeeUpdatedIntegrationEvent : IntegrationEvent
{
    public Guid EmployeeId { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string JobName { get; init; } = string.Empty;

    public EmployeeUpdatedIntegrationEvent(
        Guid employeeId,
        string firstName,
        string lastName,
        string email,
        string jobName)
    {
        EmployeeId = employeeId;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        JobName = jobName;
    }
}
