using MediLogix.src.Shared.Common;

namespace MediLogix.src.Modules.DeviceManagement.Core.Entities;

public sealed class Device : AggregateRoot, IPrototype<Device>
{
    public Guid? EmployeeId { get; set; }
    public Guid? DescriptionId { get; set; }
    public Guid? ModelId { get; set; }
    public Guid? WarrantyAndMaintenanceId { get; set; }
    public Guid? PeriodicVerificationId { get; set; }
    public Guid? OperatingTermsId { get; set; }
    public Guid? FinancialInfoId { get; set; }
    public Guid? CurrentLocationId { get; set; }

    public Description? Description { get; set; }
    public Model? Model { get; set; }
    public WarrantyAndMaintenance? WarrantyAndMaintenance { get; set; }
    public PeriodicVerification? PeriodicVerification { get; set; }
    public OperatingTerms? OperatingTerms { get; set; }
    public FinancialInfo? FinancialInfo { get; set; }
    public CurrentLocation? CurrentLocation { get; set; }
    public ICollection<Failure>? Failures { get; set; }
    public ICollection<Piece>? Pieces { get; set; }
    public ICollection<MetrologyReport> MetrologyReports { get; set; } = new List<MetrologyReport>();

    public Device Clone()
    {
        var clonedDevice = new Device
        {
            Id = Guid.NewGuid(),
            EmployeeId = null,
            DescriptionId = null,
            ModelId = null,
            WarrantyAndMaintenanceId = null,
            PeriodicVerificationId = null,
            OperatingTermsId = null,
            FinancialInfoId = null,
            CurrentLocationId = null
        };

        if (Description != null)
        {
            clonedDevice.Description = Description.Clone();
        }

        if (Model != null)
        {
            clonedDevice.Model = Model.Clone();
        }

        if (WarrantyAndMaintenance != null)
        {
            clonedDevice.WarrantyAndMaintenance = WarrantyAndMaintenance.Clone();
        }

        if (PeriodicVerification != null)
        {
            clonedDevice.PeriodicVerification = PeriodicVerification.Clone();
        }

        if (OperatingTerms != null)
        {
            clonedDevice.OperatingTerms = OperatingTerms.Clone();
        }

        if (FinancialInfo != null)
        {
            clonedDevice.FinancialInfo = FinancialInfo.Clone();
        }

        if (CurrentLocation != null)
        {
            clonedDevice.CurrentLocation = CurrentLocation.Clone();
        }

        clonedDevice.Failures = new List<Failure>();
        clonedDevice.Pieces = new List<Piece>();
        clonedDevice.MetrologyReports = new List<MetrologyReport>();

        return clonedDevice;
    }
}
