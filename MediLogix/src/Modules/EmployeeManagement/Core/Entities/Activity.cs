using MediLogix.src.Shared.Common;

namespace MediLogix.src.Modules.EmployeeManagement.Core.Entities;

public sealed class Activity : EntityBase
{
    public Guid EmployeeId { get; set; }
    public DateOnly EventDate { get; set; }
    public string EventName { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public bool IsSuccessful { get; set; }
    public string? Notes { get; set; }
    public Employee? Employee { get; set; }
}
