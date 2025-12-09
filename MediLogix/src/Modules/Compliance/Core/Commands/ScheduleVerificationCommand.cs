using MediLogix.src.Modules.Compliance.Core.DTOs;

namespace MediLogix.src.Modules.Compliance.Core.Commands;

public sealed class ScheduleVerificationCommand : IRequest<PeriodicVerificationDto>
{
    public Guid DeviceId { get; set; }
    public DateTime ScheduledDate { get; set; }
    public string? Notes { get; set; }
}
