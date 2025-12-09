using MediLogix.src.Shared.Common;

namespace MediLogix.src.Modules.DeviceManagement.Core.Entities;

public sealed class MetrologyReport : EntityBase
{
    public Guid DeviceId { get; set; }
    public string ReportNumber { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public string IssuingAuthority { get; set; } = string.Empty;
    public string Findings { get; set; } = string.Empty;
    public string Recommendations { get; set; } = string.Empty;
    public bool IsApproved { get; set; }
    public string DocumentName { get; set; } = string.Empty;
    public string? DocumentType { get; set; }
    public byte[]? DocumentData { get; set; }
    public long DocumentSize { get; set; }
    public DateTime UploadDate { get; set; }
    public Device? Device { get; set; }
}
