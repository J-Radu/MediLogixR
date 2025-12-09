using MediLogix.src.Shared.Common;

namespace MediLogix.src.Modules.DeviceManagement.Core.Entities;

public sealed class Description : EntityBase, IPrototype<Description>
{
    public string DeviceName { get; set; } = string.Empty;
    public string DeviceDescription { get; set; } = string.Empty;
    public string DeviceNumber { get; set; } = string.Empty;
    public string InventoryNumber { get; set; } = string.Empty;
    public Device? Device { get; set; }

    public Description Clone()
    {
        return new Description
        {
            Id = Guid.NewGuid(),
            DeviceName = DeviceName,
            DeviceDescription = DeviceDescription,
            DeviceNumber = string.Empty,
            InventoryNumber = string.Empty,
            Device = null
        };
    }
}
