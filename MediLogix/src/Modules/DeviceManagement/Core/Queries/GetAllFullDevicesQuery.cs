using MediLogix.src.Modules.DeviceManagement.Core.DTOs;

namespace MediLogix.src.Modules.DeviceManagement.Core.Queries;

public sealed record GetAllFullDevicesQuery : IRequest<List<FullDeviceDto>>;
