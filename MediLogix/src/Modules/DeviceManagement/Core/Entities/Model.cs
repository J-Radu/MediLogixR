using MediLogix.src.Shared.Common;

namespace MediLogix.src.Modules.DeviceManagement.Core.Entities;

public sealed class Model : EntityBase, IPrototype<Model>
{
    public string DmModel { get; set; } = string.Empty;
    public string GMDN { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public Device? Device { get; set; }

    public Model Clone()
    {
        return new Model
        {
            Id = Guid.NewGuid(),
            DmModel = DmModel,
            GMDN = GMDN,
            Manufacturer = Manufacturer,
            Country = Country,
            Device = null
        };
    }
}
