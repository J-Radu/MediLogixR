using MediLogix.src.Shared.Common;

namespace MediLogix.src.Modules.EmployeeManagement.Core.Entities;


public sealed class Employee : AggregateRoot
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int Age { get; set; }
    public string JobName { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public ICollection<Activity>? Activities { get; set; }
    public string FullName => $"{FirstName} {LastName}";
}
