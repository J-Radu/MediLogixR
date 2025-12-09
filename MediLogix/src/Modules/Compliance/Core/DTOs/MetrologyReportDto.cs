using MediLogix.src.Modules.Compliance.Core.Entities;

namespace MediLogix.src.Modules.Compliance.Core.DTOs;

public sealed class MetrologyReportDto
{
    public Guid Id { get; set; }
    public Guid PeriodicVerificationId { get; set; }
    public Guid DeviceId { get; set; }
    public DateTime ReportDate { get; set; }
    public ReportResult Result { get; set; }
    public string ResultText { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? MeasurementData { get; set; }
    public string? Recommendations { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsPassed { get; set; }
}
