namespace MediLogix.src.Modules.EmployeeManagement.Core.Commands;

public sealed class DeleteEmployeeCommand : IRequest<bool>
{
    public Guid EmployeeId { get; set; }
}
