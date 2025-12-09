using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.Compliance.Core.DTOs;
using MediLogix.src.Modules.Compliance.Core.Entities;

namespace MediLogix.src.Modules.Compliance.Core.Queries;

public sealed class GetVerificationsByDeviceQueryHandler : IRequestHandler<GetVerificationsByDeviceQuery, List<PeriodicVerificationDto>>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;

    public GetVerificationsByDeviceQueryHandler(IDbContextFactory<MediLogixDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<PeriodicVerificationDto>> Handle(GetVerificationsByDeviceQuery request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var verifications = await context.Set<PeriodicVerification>()
            .Include(v => v.MetrologyReport)
            .Where(v => v.DeviceId == request.DeviceId)
            .OrderByDescending(v => v.ScheduledDate)
            .ToListAsync(cancellationToken);

        return verifications.Select(v => new PeriodicVerificationDto
        {
            Id = v.Id,
            DeviceId = v.DeviceId,
            ScheduledDate = v.ScheduledDate,
            CompletedDate = v.CompletedDate,
            Status = v.Status,
            StatusText = v.Status.ToString(),
            Notes = v.Notes,
            PerformedByUserId = v.PerformedByUserId,
            CreatedAt = v.CreatedAt,
            IsOverdue = v.IsOverdue,
            IsCompleted = v.IsCompleted,
            MetrologyReport = v.MetrologyReport == null ? null : new MetrologyReportDto
            {
                Id = v.MetrologyReport.Id,
                PeriodicVerificationId = v.MetrologyReport.PeriodicVerificationId,
                DeviceId = v.MetrologyReport.DeviceId,
                ReportDate = v.MetrologyReport.ReportDate,
                Result = v.MetrologyReport.Result,
                ResultText = v.MetrologyReport.Result.ToString(),
                Description = v.MetrologyReport.Description,
                MeasurementData = v.MetrologyReport.MeasurementData,
                Recommendations = v.MetrologyReport.Recommendations,
                CreatedByUserId = v.MetrologyReport.CreatedByUserId,
                CreatedAt = v.MetrologyReport.CreatedAt,
                IsPassed = v.MetrologyReport.IsPassed
            }
        }).ToList();
    }
}
