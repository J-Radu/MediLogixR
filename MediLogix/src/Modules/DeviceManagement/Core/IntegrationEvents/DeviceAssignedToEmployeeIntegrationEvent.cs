using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.DeviceManagement.Core.IntegrationEvents;

public record DeviceAssignedToEmployeeIntegrationEvent : IntegrationEvent
{
    public Guid DeviceId { get; init; }
    public string DeviceName { get; init; } = string.Empty;
    public Guid EmployeeId { get; init; }

    public DeviceAssignedToEmployeeIntegrationEvent(
        Guid deviceId,
        string deviceName,
        Guid employeeId)
    {
        DeviceId = deviceId;
        DeviceName = deviceName;
        EmployeeId = employeeId;
    }
}
