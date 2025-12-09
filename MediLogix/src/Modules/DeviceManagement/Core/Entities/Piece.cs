using MediLogix.src.Shared.Common;

namespace MediLogix.src.Modules.DeviceManagement.Core.Entities;

public sealed class Piece : EntityBase
{
    public Guid DeviceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Price { get; set; }
    public DateOnly AcquisitionDate { get; set; }
    public Device? Device { get; set; }
}
