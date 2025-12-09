namespace MediLogix.src.Modules.DeviceManagement.Core.DTOs;

public sealed class PieceDto
{
    public Guid Id { get; set; }
    public Guid DeviceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Price { get; set; }
    public DateOnly AcquisitionDate { get; set; }
}
