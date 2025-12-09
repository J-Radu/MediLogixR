using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.Audit.Core.DTOs;
using MediLogix.src.Modules.Audit.Core.Entities;

namespace MediLogix.src.Modules.Audit.Core.Queries;

public sealed class GetAuditLogsQueryHandler : IRequestHandler<GetAuditLogsQuery, List<AuditLogDto>>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;

    public GetAuditLogsQueryHandler(IDbContextFactory<MediLogixDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<AuditLogDto>> Handle(GetAuditLogsQuery request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var query = context.Set<AuditLog>().AsQueryable();

        if (!string.IsNullOrEmpty(request.EventType))
        {
            query = query.Where(log => log.EventType == request.EventType);
        }

        if (!string.IsNullOrEmpty(request.SourceModule))
        {
            query = query.Where(log => log.SourceModule == request.SourceModule);
        }

        if (request.UserId.HasValue)
        {
            query = query.Where(log => log.UserId == request.UserId.Value);
        }

        if (request.EntityId.HasValue)
        {
            query = query.Where(log => log.EntityId == request.EntityId.Value);
        }

        if (request.StartDate.HasValue)
        {
            query = query.Where(log => log.Timestamp >= request.StartDate.Value);
        }

        if (request.EndDate.HasValue)
        {
            query = query.Where(log => log.Timestamp <= request.EndDate.Value);
        }

        query = query.OrderByDescending(log => log.Timestamp);

        if (request.Skip.HasValue && request.Skip.Value > 0)
        {
            query = query.Skip(request.Skip.Value);
        }

        if (request.Take.HasValue && request.Take.Value > 0)
        {
            query = query.Take(request.Take.Value);
        }

        var logs = await query.ToListAsync(cancellationToken);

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
