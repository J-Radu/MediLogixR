using MediLogix.src.Modules.Compliance.Core.DTOs;
using MediLogix.src.Modules.Compliance.Core.Entities;

namespace MediLogix.src.Modules.Compliance.Core.Commands;

public sealed class CreateMetrologyReportCommand : IRequest<MetrologyReportDto>
{
    public Guid PeriodicVerificationId { get; set; }
    public Guid DeviceId { get; set; }
    public ReportResult Result { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? MeasurementData { get; set; }
    public string? Recommendations { get; set; }
    public Guid CreatedByUserId { get; set; }
}
