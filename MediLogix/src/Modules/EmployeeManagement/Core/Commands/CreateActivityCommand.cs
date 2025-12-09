using MediLogix.src.Modules.EmployeeManagement.Core.DTOs;

namespace MediLogix.src.Modules.EmployeeManagement.Core.Commands;

public sealed class CreateActivityCommand : IRequest<ActivityDto>
{
    public Guid EmployeeId { get; set; }
    public DateOnly EventDate { get; set; }
    public string EventName { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
