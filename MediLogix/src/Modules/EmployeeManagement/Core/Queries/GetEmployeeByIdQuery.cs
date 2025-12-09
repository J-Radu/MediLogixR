using MediLogix.src.Modules.EmployeeManagement.Core.DTOs;

namespace MediLogix.src.Modules.EmployeeManagement.Core.Queries;

public sealed record GetEmployeeByIdQuery(Guid EmployeeId) : IRequest<EmployeeDto?>;
