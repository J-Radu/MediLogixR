using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.DeviceManagement.Core.DTOs;

namespace MediLogix.src.Modules.DeviceManagement.Core.Queries;

public sealed class GetAllFullDevicesQueryHandler : IRequestHandler<GetAllFullDevicesQuery, List<FullDeviceDto>>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;

    public GetAllFullDevicesQueryHandler(IDbContextFactory<MediLogixDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<FullDeviceDto>> Handle(GetAllFullDevicesQuery request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var devices = await context.Set<DeviceManagement.Core.Entities.Device>()
            .Include(d => d.Model)
            .Include(d => d.Description)
            .Include(d => d.FinancialInfo)
            .Include(d => d.OperatingTerms)
            .Include(d => d.WarrantyAndMaintenance)
            .Include(d => d.PeriodicVerification)
            .Include(d => d.CurrentLocation)
            .Include(d => d.Pieces)
            .Include(d => d.Failures)
            .ToListAsync(cancellationToken);

        return devices.Select(d => new FullDeviceDto
        {
            Id = d.Id,
            ModelId = d.Model?.Id,
            DmModel = d.Model?.DmModel ?? string.Empty,
            GMDN = d.Model?.GMDN ?? string.Empty,
            Manufacturer = d.Model?.Manufacturer ?? string.Empty,
            Country = d.Model?.Country ?? string.Empty,
            DescriptionId = d.Description?.Id,
            DeviceName = d.Description?.DeviceName ?? string.Empty,
            DeviceDescription = d.Description?.DeviceDescription ?? string.Empty,
            DeviceNumber = d.Description?.DeviceNumber ?? string.Empty,
            InventoryNumber = d.Description?.InventoryNumber ?? string.Empty,
            FinancialInfoId = d.FinancialInfo?.Id,
            AcquisitionPrice = d.FinancialInfo?.AcquisitionPrice ?? 0,
            Currency = d.FinancialInfo?.Currency ?? string.Empty,
            OperatingTermsId = d.OperatingTerms?.Id,
            ProductionDate = d.OperatingTerms?.ProductionDate ?? default,
            DeliveryDate = d.OperatingTerms?.DeliveryDate ?? default,
            InstallationDate = d.OperatingTerms?.InstallationDate ?? default,
            GuaranteeExpirationDate = d.OperatingTerms?.GuaranteeExpirationDate ?? default,
            ExploitationTime = d.OperatingTerms?.ExploitationTime ?? default,
            WarrantyAndMaintenanceId = d.WarrantyAndMaintenance?.Id,
            ContractNumber = d.WarrantyAndMaintenance?.ContractNumber ?? string.Empty,
            MaintenanceContract = d.WarrantyAndMaintenance?.MaintenanceContract ?? string.Empty,
            Provider = d.WarrantyAndMaintenance?.Provider ?? string.Empty,
            ServiceAgent = d.WarrantyAndMaintenance?.ServiceAgent ?? string.Empty,
            ExpirationDate = d.WarrantyAndMaintenance?.ExpirationDate ?? default,
            PeriodicVerificationId = d.PeriodicVerification?.Id,
            IsSubject = d.PeriodicVerification?.IsSubject ?? false,
            VerificationPeriodicityMonths = d.PeriodicVerification?.VerificationPeriodicityMonths ?? 0,
            CertificateNumber = d.PeriodicVerification?.CertificateNumber ?? string.Empty,
            LastVerificationDate = d.PeriodicVerification?.LastVerificationDate ?? default,
            IssueDate = d.PeriodicVerification?.IssueDate ?? default,
            CurrentLocationId = d.CurrentLocation?.Id,
            IMS = d.CurrentLocation?.IMS ?? string.Empty,
            Department = d.CurrentLocation?.Department ?? string.Empty,
            Localization = d.CurrentLocation?.Localization ?? string.Empty,
            Status = d.CurrentLocation?.Status ?? string.Empty,
            PieceDtos = d.Pieces?.Select(p => new PieceDto
            {
                Id = p.Id,
                DeviceId = p.DeviceId,
                Name = p.Name,
                Price = p.Price,
                AcquisitionDate = p.AcquisitionDate
            }).ToList(),
            FailureDtos = d.Failures?.Select(f => new FailureDto
            {
                Id = f.Id,
                DeviceId = f.DeviceId,
                FailureType = f.FailureType,
                FailureDescription = f.FailureDescription
            }).ToList()
        }).ToList();
    }
}
