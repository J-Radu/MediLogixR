using FluentValidation;
using MediLogix.src.Modules.EmployeeManagement.Core.Commands;

namespace MediLogix.src.Modules.EmployeeManagement.Core.Validators;

public sealed class CompleteActivityCommandValidator : AbstractValidator<CompleteActivityCommand>
{
    public CompleteActivityCommandValidator()
    {
        RuleFor(x => x.ActivityId)
            .NotEmpty().WithMessage("Activity ID is required");

        RuleFor(x => x.Notes)
            .MaximumLength(1000).WithMessage("Notes must not exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
