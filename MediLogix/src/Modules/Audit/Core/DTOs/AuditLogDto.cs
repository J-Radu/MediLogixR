namespace MediLogix.src.Modules.Audit.Core.DTOs;

public sealed class AuditLogDto
{
    public Guid Id { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string EventData { get; set; } = string.Empty;
    public string? SourceModule { get; set; }
    public Guid? UserId { get; set; }
    public Guid? EntityId { get; set; }
    public string? EntityType { get; set; }
    public string? Action { get; set; }
    public DateTime Timestamp { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
}
