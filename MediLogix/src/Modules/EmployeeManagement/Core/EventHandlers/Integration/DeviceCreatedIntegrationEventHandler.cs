using MediLogix.src.Modules.DeviceManagement.Core.IntegrationEvents;
using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.EmployeeManagement.Core.EventHandlers.Integration;

public class DeviceCreatedIntegrationEventHandler : IIntegrationEventHandler<DeviceCreatedIntegrationEvent>
{
    private readonly ILogger<DeviceCreatedIntegrationEventHandler> _logger;

    public DeviceCreatedIntegrationEventHandler(ILogger<DeviceCreatedIntegrationEventHandler> logger)
    {
        _logger = logger;
    }

    public async Task Handle(DeviceCreatedIntegrationEvent @event, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Integration Event Received: Device {DeviceId} '{DeviceName}' created and assigned to Employee {EmployeeId}",
            @event.DeviceId,
            @event.DeviceName,
            @event.EmployeeId);

        if (@event.EmployeeId.HasValue)
        {
            _logger.LogInformation(
                "Device {DeviceId} has been assigned to Employee {EmployeeId}",
                @event.DeviceId,
                @event.EmployeeId.Value);
        }

        await Task.CompletedTask;
    }
}
