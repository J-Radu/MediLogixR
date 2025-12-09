using FluentValidation;
using MediLogix.src.Modules.Compliance.Core.Commands;

namespace MediLogix.src.Modules.Compliance.Core.Validators;

public sealed class CompleteVerificationCommandValidator : AbstractValidator<CompleteVerificationCommand>
{
    public CompleteVerificationCommandValidator()
    {
        RuleFor(x => x.VerificationId)
            .NotEmpty().WithMessage("Verification ID is required");

        RuleFor(x => x.PerformedByUserId)
            .NotEmpty().WithMessage("Performed by user ID is required");

        RuleFor(x => x.Notes)
            .MaximumLength(1000).WithMessage("Notes must not exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
