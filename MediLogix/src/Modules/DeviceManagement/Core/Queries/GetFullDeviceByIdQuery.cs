using MediLogix.src.Modules.DeviceManagement.Core.DTOs;

namespace MediLogix.src.Modules.DeviceManagement.Core.Queries;

public sealed record GetFullDeviceByIdQuery(Guid DeviceId) : IRequest<FullDeviceDto?>;
