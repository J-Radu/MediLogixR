using MediLogix.src.Modules.Compliance.Core.Entities;

namespace MediLogix.src.Modules.Compliance.Core.DTOs;

public sealed class PeriodicVerificationDto
{
    public Guid Id { get; set; }
    public Guid DeviceId { get; set; }
    public DateTime ScheduledDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public VerificationStatus Status { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public Guid? PerformedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsOverdue { get; set; }
    public bool IsCompleted { get; set; }
    public MetrologyReportDto? MetrologyReport { get; set; }
}
