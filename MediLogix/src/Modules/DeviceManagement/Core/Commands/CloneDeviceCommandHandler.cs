using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.DeviceManagement.Core.DomainEvents;
using MediLogix.src.Modules.DeviceManagement.Core.DTOs;
using MediLogix.src.Modules.DeviceManagement.Core.Entities;
using MediLogix.src.Modules.DeviceManagement.Core.IntegrationEvents;
using MediLogix.src.Shared.Events.EventBus;
using Microsoft.EntityFrameworkCore;

namespace MediLogix.src.Modules.DeviceManagement.Core.Commands;

public sealed class CloneDeviceCommandHandler : IRequestHandler<CloneDeviceCommand, FullDeviceDto>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;
    private readonly IEventBus _eventBus;

    public CloneDeviceCommandHandler(
        IDbContextFactory<MediLogixDbContext> contextFactory,
        IEventBus eventBus)
    {
        _contextFactory = contextFactory;
        _eventBus = eventBus;
    }

    public async Task<FullDeviceDto> Handle(CloneDeviceCommand request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        // Load source device with all related entities
        var sourceDevice = await context.Set<Device>()
            .Include(d => d.Model)
            .Include(d => d.Description)
            .Include(d => d.FinancialInfo)
            .Include(d => d.OperatingTerms)
            .Include(d => d.WarrantyAndMaintenance)
            .Include(d => d.PeriodicVerification)
            .Include(d => d.CurrentLocation)
            .FirstOrDefaultAsync(d => d.Id == request.SourceDeviceId, cancellationToken);

        if (sourceDevice == null)
        {
            throw new InvalidOperationException($"Device with ID {request.SourceDeviceId} not found.");
        }

        // Use Prototype Pattern - Clone the device
        var clonedDevice = sourceDevice.Clone();

        // Assign to employee if specified
        if (request.EmployeeId.HasValue)
        {
            clonedDevice.EmployeeId = request.EmployeeId.Value;
        }

        // Add domain event for cloned device
        var deviceName = clonedDevice.Description?.DeviceName ?? "Unknown";
        clonedDevice.AddDomainEvent(new DeviceClonedDomainEvent(
            clonedDevice.Id,
            request.SourceDeviceId,
            deviceName));

        // Persist the cloned device
        await context.Set<Device>().AddAsync(clonedDevice, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        // Publish integration event
        var integrationEvent = new DeviceCreatedIntegrationEvent(
            clonedDevice.Id,
            deviceName,
            clonedDevice.Description?.DeviceNumber ?? string.Empty,
            clonedDevice.EmployeeId);

        await _eventBus.PublishAsync(integrationEvent, cancellationToken);

        return MapToDto(clonedDevice);
    }

    private static FullDeviceDto MapToDto(Device device)
    {
        return new FullDeviceDto
        {
            Id = device.Id,
            ModelId = device.Model?.Id ?? Guid.Empty,
            DmModel = device.Model?.DmModel ?? string.Empty,
            GMDN = device.Model?.GMDN ?? string.Empty,
            Manufacturer = device.Model?.Manufacturer ?? string.Empty,
            Country = device.Model?.Country ?? string.Empty,
            DescriptionId = device.Description?.Id ?? Guid.Empty,
            DeviceName = device.Description?.DeviceName ?? string.Empty,
            DeviceDescription = device.Description?.DeviceDescription ?? string.Empty,
            DeviceNumber = device.Description?.DeviceNumber ?? string.Empty,
            InventoryNumber = device.Description?.InventoryNumber ?? string.Empty,
            FinancialInfoId = device.FinancialInfo?.Id ?? Guid.Empty,
            AcquisitionPrice = device.FinancialInfo?.AcquisitionPrice ?? 0,
            Currency = device.FinancialInfo?.Currency ?? string.Empty,
            OperatingTermsId = device.OperatingTerms?.Id ?? Guid.Empty,
            ProductionDate = device.OperatingTerms?.ProductionDate ?? default,
            DeliveryDate = device.OperatingTerms?.DeliveryDate ?? default,
            InstallationDate = device.OperatingTerms?.InstallationDate ?? default,
            GuaranteeExpirationDate = device.OperatingTerms?.GuaranteeExpirationDate ?? default,
            ExploitationTime = device.OperatingTerms?.ExploitationTime ?? default,
            WarrantyAndMaintenanceId = device.WarrantyAndMaintenance?.Id ?? Guid.Empty,
            ContractNumber = device.WarrantyAndMaintenance?.ContractNumber ?? string.Empty,
            MaintenanceContract = device.WarrantyAndMaintenance?.MaintenanceContract ?? string.Empty,
            Provider = device.WarrantyAndMaintenance?.Provider ?? string.Empty,
            ServiceAgent = device.WarrantyAndMaintenance?.ServiceAgent ?? string.Empty,
            ExpirationDate = device.WarrantyAndMaintenance?.ExpirationDate ?? default,
            PeriodicVerificationId = device.PeriodicVerification?.Id ?? Guid.Empty,
            IsSubject = device.PeriodicVerification?.IsSubject ?? false,
            VerificationPeriodicityMonths = device.PeriodicVerification?.VerificationPeriodicityMonths ?? 0,
            CertificateNumber = device.PeriodicVerification?.CertificateNumber ?? string.Empty,
            LastVerificationDate = device.PeriodicVerification?.LastVerificationDate ?? default,
            IssueDate = device.PeriodicVerification?.IssueDate ?? default,
            CurrentLocationId = device.CurrentLocation?.Id ?? Guid.Empty,
            IMS = device.CurrentLocation?.IMS ?? string.Empty,
            Department = device.CurrentLocation?.Department ?? string.Empty,
            Localization = device.CurrentLocation?.Localization ?? string.Empty,
            Status = device.CurrentLocation?.Status ?? string.Empty
        };
    }
}
