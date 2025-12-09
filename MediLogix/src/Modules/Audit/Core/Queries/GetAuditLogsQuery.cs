using MediLogix.src.Modules.Audit.Core.DTOs;

namespace MediLogix.src.Modules.Audit.Core.Queries;

public sealed class GetAuditLogsQuery : IRequest<List<AuditLogDto>>
{
    public string? EventType { get; set; }
    public string? SourceModule { get; set; }
    public Guid? UserId { get; set; }
    public Guid? EntityId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? Take { get; set; } = 100; // Default limit
    public int? Skip { get; set; } = 0;
}
