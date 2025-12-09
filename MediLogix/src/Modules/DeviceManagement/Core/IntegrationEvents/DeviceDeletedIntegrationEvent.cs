using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.DeviceManagement.Core.IntegrationEvents;

public record DeviceDeletedIntegrationEvent : IntegrationEvent
{
    public Guid DeviceId { get; init; }
    public string DeviceName { get; init; } = string.Empty;

    public DeviceDeletedIntegrationEvent(Guid deviceId, string deviceName)
    {
        DeviceId = deviceId;
        DeviceName = deviceName;
    }
}
