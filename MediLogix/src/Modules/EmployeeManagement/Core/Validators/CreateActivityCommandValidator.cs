using FluentValidation;
using MediLogix.src.Modules.EmployeeManagement.Core.Commands;

namespace MediLogix.src.Modules.EmployeeManagement.Core.Validators;

public sealed class CreateActivityCommandValidator : AbstractValidator<CreateActivityCommand>
{
    public CreateActivityCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .NotEmpty().WithMessage("Employee ID is required");

        RuleFor(x => x.EventDate)
            .NotEmpty().WithMessage("Event date is required")
            .Must(date => date != default).WithMessage("Event date must be a valid date");

        RuleFor(x => x.EventName)
            .NotEmpty().WithMessage("Event name is required")
            .MaximumLength(300).WithMessage("Event name must not exceed 300 characters");

        RuleFor(x => x.Notes)
            .MaximumLength(1000).WithMessage("Notes must not exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
