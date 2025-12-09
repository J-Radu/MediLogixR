using MediLogix.src.Shared.Common;

namespace MediLogix.src.Modules.Compliance.Core.Entities;

public sealed class MetrologyReport : EntityBase
{
    public Guid PeriodicVerificationId { get; set; }
    public Guid DeviceId { get; set; }
    public DateTime ReportDate { get; set; }
    public ReportResult Result { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? MeasurementData { get; set; }
    public string? Recommendations { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public PeriodicVerification? PeriodicVerification { get; set; }

    public bool IsPassed => Result == ReportResult.Passed;
}

public enum ReportResult
{
    Passed = 0,
    Failed = 1,
    ConditionallyPassed = 2
}
