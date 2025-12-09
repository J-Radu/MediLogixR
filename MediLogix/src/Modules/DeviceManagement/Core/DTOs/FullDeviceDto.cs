namespace MediLogix.src.Modules.DeviceManagement.Core.DTOs;

public sealed class FullDeviceDto
{
    public Guid Id { get; set; }

    // Model
    public Guid? ModelId { get; set; }
    public string DmModel { get; set; } = string.Empty;
    public string GMDN { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;

    // Description
    public Guid? DescriptionId { get; set; }
    public string DeviceName { get; set; } = string.Empty;
    public string DeviceDescription { get; set; } = string.Empty;
    public string DeviceNumber { get; set; } = string.Empty;
    public string InventoryNumber { get; set; } = string.Empty;

    // FinancialInfo
    public Guid? FinancialInfoId { get; set; }
    public double AcquisitionPrice { get; set; }
    public string Currency { get; set; } = string.Empty;

    // OperatingTerms
    public Guid? OperatingTermsId { get; set; }
    public DateOnly ProductionDate { get; set; }
    public DateOnly DeliveryDate { get; set; }
    public DateOnly InstallationDate { get; set; }
    public DateOnly GuaranteeExpirationDate { get; set; }
    public DateOnly ExploitationTime { get; set; }

    // WarrantyAndMaintenance
    public Guid? WarrantyAndMaintenanceId { get; set; }
    public string ContractNumber { get; set; } = string.Empty;
    public string MaintenanceContract { get; set; } = string.Empty;
    public string Provider { get; set; } = string.Empty;
    public string ServiceAgent { get; set; } = string.Empty;
    public DateOnly ExpirationDate { get; set; }

    // PeriodicVerification
    public Guid? PeriodicVerificationId { get; set; }
    public bool IsSubject { get; set; }
    public short VerificationPeriodicityMonths { get; set; }
    public string CertificateNumber { get; set; } = string.Empty;
    public DateOnly LastVerificationDate { get; set; }
    public DateOnly IssueDate { get; set; }

    // CurrentLocation
    public Guid? CurrentLocationId { get; set; }
    public string IMS { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Localization { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;

    // Piece
    public ICollection<PieceDto>? PieceDtos { get; set; }

    // Failure
    public ICollection<FailureDto>? FailureDtos { get; set; }
}
