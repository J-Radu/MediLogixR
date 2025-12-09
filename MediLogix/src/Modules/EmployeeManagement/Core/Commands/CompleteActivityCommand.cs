namespace MediLogix.src.Modules.EmployeeManagement.Core.Commands;

public sealed class CompleteActivityCommand : IRequest<bool>
{
    public Guid ActivityId { get; set; }
    public bool IsSuccessful { get; set; }
    public string? Notes { get; set; }
}
