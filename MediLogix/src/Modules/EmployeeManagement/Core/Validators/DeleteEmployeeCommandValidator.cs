using FluentValidation;
using MediLogix.src.Modules.EmployeeManagement.Core.Commands;

namespace MediLogix.src.Modules.EmployeeManagement.Core.Validators;

public sealed class DeleteEmployeeCommandValidator : AbstractValidator<DeleteEmployeeCommand>
{
    public DeleteEmployeeCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .NotEmpty().WithMessage("Employee ID is required");
    }
}
