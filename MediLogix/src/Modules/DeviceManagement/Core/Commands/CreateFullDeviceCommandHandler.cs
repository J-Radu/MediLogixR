using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.DeviceManagement.Core.DomainEvents;
using MediLogix.src.Modules.DeviceManagement.Core.DTOs;
using MediLogix.src.Modules.DeviceManagement.Core.Entities;
using MediLogix.src.Modules.DeviceManagement.Core.IntegrationEvents;
using MediLogix.src.Shared.Events.EventBus;

namespace MediLogix.src.Modules.DeviceManagement.Core.Commands;

public sealed class CreateFullDeviceCommandHandler : IRequestHandler<CreateFullDeviceCommand, FullDeviceDto>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;
    private readonly IEventBus _eventBus;

    public CreateFullDeviceCommandHandler(
        IDbContextFactory<MediLogixDbContext> contextFactory,
        IEventBus eventBus)
    {
        _contextFactory = contextFactory;
        _eventBus = eventBus;
    }

    public async Task<FullDeviceDto> Handle(CreateFullDeviceCommand request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var device = new Device
        {
            Id = Guid.NewGuid(),
            EmployeeId = request.EmployeeId
        };

        var model = new Model
        {
            Id = request.ModelId,
            DmModel = request.DmModel,
            GMDN = request.GMDN,
            Manufacturer = request.Manufacturer,
            Country = request.Country
        };
        device.Model = model;

        var description = new Description
        {
            Id = request.DescriptionId,
            DeviceName = request.DeviceName,
            DeviceDescription = request.DeviceDescription,
            DeviceNumber = request.DeviceNumber,
            InventoryNumber = request.InventoryNumber
        };
        device.Description = description;

        var financialInfo = new FinancialInfo
        {
            Id = request.FinancialInfoId,
            AcquisitionPrice = request.AcquisitionPrice,
            Currency = request.Currency
        };
        device.FinancialInfo = financialInfo;

        var operatingTerms = new OperatingTerms
        {
            Id = request.OperatingTermsId,
            ProductionDate = request.ProductionDate,
            DeliveryDate = request.DeliveryDate,
            InstallationDate = request.InstallationDate,
            GuaranteeExpirationDate = request.GuaranteeExpirationDate,
            ExploitationTime = request.ExploitationTime
        };
        device.OperatingTerms = operatingTerms;

        var warrantyAndMaintenance = new WarrantyAndMaintenance
        {
            Id = request.WarrantyAndMaintenanceId,
            ContractNumber = request.ContractNumber,
            MaintenanceContract = request.MaintenanceContract,
            Provider = request.Provider,
            ServiceAgent = request.ServiceAgent,
            ExpirationDate = request.ExpirationDate
        };
        device.WarrantyAndMaintenance = warrantyAndMaintenance;

        var periodicVerification = new PeriodicVerification
        {
            Id = request.PeriodicVerificationId,
            IsSubject = request.IsSubject,
            VerificationPeriodicityMonths = request.VerificationPeriodicityMonths,
            CertificateNumber = request.CertificateNumber,
            LastVerificationDate = request.LastVerificationDate,
            IssueDate = request.IssueDate
        };
        device.PeriodicVerification = periodicVerification;

        var currentLocation = new CurrentLocation
        {
            Id = request.CurrentLocationId,
            IMS = request.IMS,
            Department = request.Department,
            Localization = request.Localization,
            Status = request.Status
        };
        device.CurrentLocation = currentLocation;

        device.AddDomainEvent(new DeviceCreatedDomainEvent(device.Id, description.DeviceName));

        await context.Set<Device>().AddAsync(device, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        var integrationEvent = new DeviceCreatedIntegrationEvent(
            device.Id,
            description.DeviceName,
            description.DeviceNumber,
            request.EmployeeId);

        await _eventBus.PublishAsync(integrationEvent, cancellationToken);

        return MapToDto(device, model, description, financialInfo, operatingTerms,
            warrantyAndMaintenance, periodicVerification, currentLocation);
    }

    private static FullDeviceDto MapToDto(
        Device device,
        Model model,
        Description description,
        FinancialInfo financialInfo,
        OperatingTerms operatingTerms,
        WarrantyAndMaintenance warrantyAndMaintenance,
        PeriodicVerification periodicVerification,
        CurrentLocation currentLocation)
    {
        return new FullDeviceDto
        {
            Id = device.Id,
            ModelId = model.Id,
            DmModel = model.DmModel,
            GMDN = model.GMDN,
            Manufacturer = model.Manufacturer,
            Country = model.Country,
            DescriptionId = description.Id,
            DeviceName = description.DeviceName,
            DeviceDescription = description.DeviceDescription,
            DeviceNumber = description.DeviceNumber,
            InventoryNumber = description.InventoryNumber,
            FinancialInfoId = financialInfo.Id,
            AcquisitionPrice = financialInfo.AcquisitionPrice,
            Currency = financialInfo.Currency,
            OperatingTermsId = operatingTerms.Id,
            ProductionDate = operatingTerms.ProductionDate,
            DeliveryDate = operatingTerms.DeliveryDate,
            InstallationDate = operatingTerms.InstallationDate,
            GuaranteeExpirationDate = operatingTerms.GuaranteeExpirationDate,
            ExploitationTime = operatingTerms.ExploitationTime,
            WarrantyAndMaintenanceId = warrantyAndMaintenance.Id,
            ContractNumber = warrantyAndMaintenance.ContractNumber,
            MaintenanceContract = warrantyAndMaintenance.MaintenanceContract,
            Provider = warrantyAndMaintenance.Provider,
            ServiceAgent = warrantyAndMaintenance.ServiceAgent,
            ExpirationDate = warrantyAndMaintenance.ExpirationDate,
            PeriodicVerificationId = periodicVerification.Id,
            IsSubject = periodicVerification.IsSubject,
            VerificationPeriodicityMonths = periodicVerification.VerificationPeriodicityMonths,
            CertificateNumber = periodicVerification.CertificateNumber,
            LastVerificationDate = periodicVerification.LastVerificationDate,
            IssueDate = periodicVerification.IssueDate,
            CurrentLocationId = currentLocation.Id,
            IMS = currentLocation.IMS,
            Department = currentLocation.Department,
            Localization = currentLocation.Localization,
            Status = currentLocation.Status
        };
    }
}
