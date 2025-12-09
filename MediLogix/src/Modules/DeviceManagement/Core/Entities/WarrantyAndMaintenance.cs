using MediLogix.src.Shared.Common;

namespace MediLogix.src.Modules.DeviceManagement.Core.Entities;

public sealed class WarrantyAndMaintenance : EntityBase, IPrototype<WarrantyAndMaintenance>
{
    public string ContractNumber { get; set; } = string.Empty;
    public string MaintenanceContract { get; set; } = string.Empty;
    public string Provider { get; set; } = string.Empty;
    public string ServiceAgent { get; set; } = string.Empty;
    public DateOnly ExpirationDate { get; set; }
    public Device? Device { get; set; }

    public WarrantyAndMaintenance Clone()
    {
        return new WarrantyAndMaintenance
        {
            Id = Guid.NewGuid(),
            ContractNumber = string.Empty,
            MaintenanceContract = MaintenanceContract,
            Provider = Provider,
            ServiceAgent = ServiceAgent,
            ExpirationDate = ExpirationDate,
            Device = null
        };
    }
}
