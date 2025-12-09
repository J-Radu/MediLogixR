using MediLogix.src.Shared.Common;

namespace MediLogix.src.Modules.DeviceManagement.Core.Entities;

public sealed class CurrentLocation : EntityBase, IPrototype<CurrentLocation>
{
    public string IMS { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Localization { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public Device? Device { get; set; }

    public CurrentLocation Clone()
    {
        return new CurrentLocation
        {
            Id = Guid.NewGuid(),
            IMS = IMS,
            Department = Department,
            Localization = Localization,
            Status = Status,
            Device = null
        };
    }
}
