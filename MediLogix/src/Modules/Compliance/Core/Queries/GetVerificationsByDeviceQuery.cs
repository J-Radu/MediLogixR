using MediLogix.src.Modules.Compliance.Core.DTOs;

namespace MediLogix.src.Modules.Compliance.Core.Queries;

public sealed class GetVerificationsByDeviceQuery : IRequest<List<PeriodicVerificationDto>>
{
    public Guid DeviceId { get; set; }
}
