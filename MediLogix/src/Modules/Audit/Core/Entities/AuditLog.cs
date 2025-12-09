using MediLogix.src.Shared.Common;

namespace MediLogix.src.Modules.Audit.Core.Entities;

public sealed class AuditLog : EntityBase
{
    public string EventType { get; set; } = string.Empty;
    public string EventData { get; set; } = string.Empty;
    public string? SourceModule { get; set; }
    public Guid? UserId { get; set; }
    public Guid? EntityId { get; set; }
    public string? EntityType { get; set; }
    public string? Action { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
}
