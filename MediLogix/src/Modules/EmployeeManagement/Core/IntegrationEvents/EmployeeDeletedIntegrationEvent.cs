using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.EmployeeManagement.Core.IntegrationEvents;

public record EmployeeDeletedIntegrationEvent : IntegrationEvent
{
    public Guid EmployeeId { get; init; }
    public string FullName { get; init; } = string.Empty;

    public EmployeeDeletedIntegrationEvent(Guid employeeId, string fullName)
    {
        EmployeeId = employeeId;
        FullName = fullName;
    }
}
