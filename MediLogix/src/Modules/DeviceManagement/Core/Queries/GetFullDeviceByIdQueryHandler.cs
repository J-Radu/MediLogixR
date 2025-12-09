using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.DeviceManagement.Core.DTOs;

namespace MediLogix.src.Modules.DeviceManagement.Core.Queries;

public sealed class GetFullDeviceByIdQueryHandler : IRequestHandler<GetFullDeviceByIdQuery, FullDeviceDto?>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;

    public GetFullDeviceByIdQueryHandler(IDbContextFactory<MediLogixDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<FullDeviceDto?> Handle(GetFullDeviceByIdQuery request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var device = await context.Set<DeviceManagement.Core.Entities.Device>()
            .Include(d => d.Model)
            .Include(d => d.Description)
            .Include(d => d.FinancialInfo)
            .Include(d => d.OperatingTerms)
            .Include(d => d.WarrantyAndMaintenance)
            .Include(d => d.PeriodicVerification)
            .Include(d => d.CurrentLocation)
            .Include(d => d.Pieces)
            .Include(d => d.Failures)
            .FirstOrDefaultAsync(d => d.Id == request.DeviceId, cancellationToken);

        if (device == null)
            return null;

        return new FullDeviceDto
        {
            Id = device.Id,
            ModelId = device.Model?.Id,
            DmModel = device.Model?.DmModel ?? string.Empty,
            GMDN = device.Model?.GMDN ?? string.Empty,
            Manufacturer = device.Model?.Manufacturer ?? string.Empty,
            Country = device.Model?.Country ?? string.Empty,
            DescriptionId = device.Description?.Id,
            DeviceName = device.Description?.DeviceName ?? string.Empty,
            DeviceDescription = device.Description?.DeviceDescription ?? string.Empty,
            DeviceNumber = device.Description?.DeviceNumber ?? string.Empty,
            InventoryNumber = device.Description?.InventoryNumber ?? string.Empty,
            FinancialInfoId = device.FinancialInfo?.Id,
            AcquisitionPrice = device.FinancialInfo?.AcquisitionPrice ?? 0,
            Currency = device.FinancialInfo?.Currency ?? string.Empty,
            OperatingTermsId = device.OperatingTerms?.Id,
            ProductionDate = device.OperatingTerms?.ProductionDate ?? default,
            DeliveryDate = device.OperatingTerms?.DeliveryDate ?? default,
            InstallationDate = device.OperatingTerms?.InstallationDate ?? default,
            GuaranteeExpirationDate = device.OperatingTerms?.GuaranteeExpirationDate ?? default,
            ExploitationTime = device.OperatingTerms?.ExploitationTime ?? default,
            WarrantyAndMaintenanceId = device.WarrantyAndMaintenance?.Id,
            ContractNumber = device.WarrantyAndMaintenance?.ContractNumber ?? string.Empty,
            MaintenanceContract = device.WarrantyAndMaintenance?.MaintenanceContract ?? string.Empty,
            Provider = device.WarrantyAndMaintenance?.Provider ?? string.Empty,
            ServiceAgent = device.WarrantyAndMaintenance?.ServiceAgent ?? string.Empty,
            ExpirationDate = device.WarrantyAndMaintenance?.ExpirationDate ?? default,
            PeriodicVerificationId = device.PeriodicVerification?.Id,
            IsSubject = device.PeriodicVerification?.IsSubject ?? false,
            VerificationPeriodicityMonths = device.PeriodicVerification?.VerificationPeriodicityMonths ?? 0,
            CertificateNumber = device.PeriodicVerification?.CertificateNumber ?? string.Empty,
            LastVerificationDate = device.PeriodicVerification?.LastVerificationDate ?? default,
            IssueDate = device.PeriodicVerification?.IssueDate ?? default,
            CurrentLocationId = device.CurrentLocation?.Id,
            IMS = device.CurrentLocation?.IMS ?? string.Empty,
            Department = device.CurrentLocation?.Department ?? string.Empty,
            Localization = device.CurrentLocation?.Localization ?? string.Empty,
            Status = device.CurrentLocation?.Status ?? string.Empty,
            PieceDtos = device.Pieces?.Select(p => new PieceDto
            {
                Id = p.Id,
                DeviceId = p.DeviceId,
                Name = p.Name,
                Price = p.Price,
                AcquisitionDate = p.AcquisitionDate
            }).ToList(),
            FailureDtos = device.Failures?.Select(f => new FailureDto
            {
                Id = f.Id,
                DeviceId = f.DeviceId,
                FailureType = f.FailureType,
                FailureDescription = f.FailureDescription
            }).ToList()
        };
    }
}
