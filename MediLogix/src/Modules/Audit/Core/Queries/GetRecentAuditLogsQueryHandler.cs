using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.Audit.Core.DTOs;
using MediLogix.src.Modules.Audit.Core.Entities;

namespace MediLogix.src.Modules.Audit.Core.Queries;

public sealed class GetRecentAuditLogsQueryHandler : IRequestHandler<GetRecentAuditLogsQuery, List<AuditLogDto>>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;

    public GetRecentAuditLogsQueryHandler(IDbContextFactory<MediLogixDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<AuditLogDto>> Handle(GetRecentAuditLogsQuery request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var logs = await context.Set<AuditLog>()
            .OrderByDescending(log => log.Timestamp)
            .Take(request.Count)
            .ToListAsync(cancellationToken);

        return logs.Select(log => new AuditLogDto
        {
            Id = log.Id,
            EventType = log.EventType,
            EventData = log.EventData,
            SourceModule = log.SourceModule,
            UserId = log.UserId,
            EntityId = log.EntityId,
            EntityType = log.EntityType,
            Action = log.Action,
            Timestamp = log.Timestamp,
            IpAddress = log.IpAddress,
            UserAgent = log.UserAgent
        }).ToList();
    }
}
