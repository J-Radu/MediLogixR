namespace MediLogix.src.Modules.DeviceManagement.Core.DTOs;

public sealed class FailureDto
{
    public Guid Id { get; set; }
    public Guid DeviceId { get; set; }
    public string? FailureType { get; set; }
    public string? FailureDescription { get; set; }
}
