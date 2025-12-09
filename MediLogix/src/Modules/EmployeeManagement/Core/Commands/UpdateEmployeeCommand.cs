using MediLogix.src.Modules.EmployeeManagement.Core.DTOs;

namespace MediLogix.src.Modules.EmployeeManagement.Core.Commands;

public sealed class UpdateEmployeeCommand : IRequest<EmployeeDto?>
{
    public Guid EmployeeId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int Age { get; set; }
    public string JobName { get; set; } = string.Empty;
}
