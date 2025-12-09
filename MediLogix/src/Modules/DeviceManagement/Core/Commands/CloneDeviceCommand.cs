using MediLogix.src.Modules.DeviceManagement.Core.DTOs;

namespace MediLogix.src.Modules.DeviceManagement.Core.Commands;

public sealed class CloneDeviceCommand : IRequest<FullDeviceDto>
{
    public Guid SourceDeviceId { get; set; }
    public Guid? EmployeeId { get; set; }
}
