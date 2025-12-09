using MediLogix.src.Shared.Common;

namespace MediLogix.src.Modules.DeviceManagement.Core.Entities;

public sealed class FinancialInfo : EntityBase, IPrototype<FinancialInfo>
{
    public double AcquisitionPrice { get; set; }
    public string Currency { get; set; } = string.Empty;
    public Device? Device { get; set; }

    public FinancialInfo Clone()
    {
        return new FinancialInfo
        {
            Id = Guid.NewGuid(),
            AcquisitionPrice = AcquisitionPrice,
            Currency = Currency,
            Device = null
        };
    }
}
