using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.Compliance.Core.DTOs;
using MediLogix.src.Modules.Compliance.Core.Entities;

namespace MediLogix.src.Modules.Compliance.Core.Commands;

public sealed class CreateMetrologyReportCommandHandler : IRequestHandler<CreateMetrologyReportCommand, MetrologyReportDto>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;
    private readonly ILogger<CreateMetrologyReportCommandHandler> _logger;

    public CreateMetrologyReportCommandHandler(
        IDbContextFactory<MediLogixDbContext> contextFactory,
        ILogger<CreateMetrologyReportCommandHandler> logger)
    {
        _contextFactory = contextFactory;
        _logger = logger;
    }

    public async Task<MetrologyReportDto> Handle(CreateMetrologyReportCommand request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var verification = await context.Set<PeriodicVerification>()
            .FirstOrDefaultAsync(v => v.Id == request.PeriodicVerificationId, cancellationToken);

        if (verification == null)
        {
            throw new InvalidOperationException($"Verification {request.PeriodicVerificationId} not found");
        }

        if (verification.Status != VerificationStatus.Completed)
        {
            throw new InvalidOperationException($"Verification {request.PeriodicVerificationId} is not completed yet");
        }

        var existingReport = await context.Set<MetrologyReport>()
            .FirstOrDefaultAsync(r => r.PeriodicVerificationId == request.PeriodicVerificationId, cancellationToken);

        if (existingReport != null)
        {
            throw new InvalidOperationException($"Report already exists for verification {request.PeriodicVerificationId}");
        }

        var report = new MetrologyReport
        {
            Id = Guid.NewGuid(),
            PeriodicVerificationId = request.PeriodicVerificationId,
            DeviceId = request.DeviceId,
            ReportDate = DateTime.UtcNow,
            Result = request.Result,
            Description = request.Description,
            MeasurementData = request.MeasurementData,
            Recommendations = request.Recommendations,
            CreatedByUserId = request.CreatedByUserId,
            CreatedAt = DateTime.UtcNow
        };

        await context.Set<MetrologyReport>().AddAsync(report, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Metrology report created for verification {VerificationId} with result {Result}",
            request.PeriodicVerificationId, request.Result);

        return new MetrologyReportDto
        {
            Id = report.Id,
            PeriodicVerificationId = report.PeriodicVerificationId,
            DeviceId = report.DeviceId,
            ReportDate = report.ReportDate,
            Result = report.Result,
            ResultText = report.Result.ToString(),
            Description = report.Description,
            MeasurementData = report.MeasurementData,
            Recommendations = report.Recommendations,
            CreatedByUserId = report.CreatedByUserId,
            CreatedAt = report.CreatedAt,
            IsPassed = report.IsPassed
        };
    }
}
