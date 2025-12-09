using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.DeviceManagement.Core.IntegrationEvents;

public record DeviceCreatedIntegrationEvent : IntegrationEvent
{
    public Guid DeviceId { get; init; }
    public string DeviceName { get; init; } = string.Empty;
    public string SerialNumber { get; init; } = string.Empty;
    public Guid? EmployeeId { get; init; }

    public DeviceCreatedIntegrationEvent(
        Guid deviceId,
        string deviceName,
        string serialNumber,
        Guid? employeeId)
    {
        DeviceId = deviceId;
        DeviceName = deviceName;
        SerialNumber = serialNumber;
        EmployeeId = employeeId;
    }
}
