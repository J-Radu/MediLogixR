using MediLogix.src.Shared.Common;

namespace MediLogix.src.Modules.Compliance.Core.Entities;

public sealed class PeriodicVerification : AggregateRoot
{
    public Guid DeviceId { get; set; }
    public DateTime ScheduledDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public VerificationStatus Status { get; set; } = VerificationStatus.Scheduled;
    public string? Notes { get; set; }
    public Guid? PerformedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public MetrologyReport? MetrologyReport { get; set; }
    public bool IsOverdue => Status == VerificationStatus.Scheduled && ScheduledDate < DateTime.UtcNow;
    public bool IsCompleted => Status == VerificationStatus.Completed;
}

public enum VerificationStatus
{
    Scheduled = 0,
    InProgress = 1,
    Completed = 2,
    Cancelled = 3
}
