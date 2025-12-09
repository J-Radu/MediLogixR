using MediLogix.src.Shared.Common;

namespace MediLogix.src.Modules.DeviceManagement.Core.Entities;

public sealed class OperatingTerms : EntityBase, IPrototype<OperatingTerms>
{
    public DateOnly ProductionDate { get; set; }
    public DateOnly DeliveryDate { get; set; }
    public DateOnly InstallationDate { get; set; }
    public DateOnly GuaranteeExpirationDate { get; set; }
    public DateOnly ExploitationTime { get; set; }
    public Device? Device { get; set; }

    public OperatingTerms Clone()
    {
        return new OperatingTerms
        {
            Id = Guid.NewGuid(),
            ProductionDate = ProductionDate,
            DeliveryDate = DeliveryDate,
            InstallationDate = InstallationDate,
            GuaranteeExpirationDate = GuaranteeExpirationDate,
            ExploitationTime = ExploitationTime,
            Device = null
        };
    }
}
