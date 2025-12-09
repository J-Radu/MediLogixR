using FluentValidation;
using MediLogix.src.Modules.Compliance.Core.Commands;

namespace MediLogix.src.Modules.Compliance.Core.Validators;

public sealed class ScheduleVerificationCommandValidator : AbstractValidator<ScheduleVerificationCommand>
{
    public ScheduleVerificationCommandValidator()
    {
        RuleFor(x => x.DeviceId)
            .NotEmpty().WithMessage("Device ID is required");

        RuleFor(x => x.ScheduledDate)
            .NotEmpty().WithMessage("Scheduled date is required")
            .Must(date => date > DateTime.UtcNow).WithMessage("Scheduled date must be in the future");

        RuleFor(x => x.Notes)
            .MaximumLength(1000).WithMessage("Notes must not exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
