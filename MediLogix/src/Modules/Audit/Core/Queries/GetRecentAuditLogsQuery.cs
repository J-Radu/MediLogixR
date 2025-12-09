using MediLogix.src.Modules.Audit.Core.DTOs;

namespace MediLogix.src.Modules.Audit.Core.Queries;

public sealed class GetRecentAuditLogsQuery : IRequest<List<AuditLogDto>>
{
    public int Count { get; set; } = 50; 
}
