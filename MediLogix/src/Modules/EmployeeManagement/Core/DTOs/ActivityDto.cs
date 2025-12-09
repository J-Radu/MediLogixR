namespace MediLogix.src.Modules.EmployeeManagement.Core.DTOs;

public sealed class ActivityDto
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public DateOnly EventDate { get; set; }
    public string EventName { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public bool IsSuccessful { get; set; }
    public string? Notes { get; set; }
}
