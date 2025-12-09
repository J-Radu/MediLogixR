using FluentValidation;
using MediLogix.src.Modules.Compliance.Core.Commands;

namespace MediLogix.src.Modules.Compliance.Core.Validators;

public sealed class CreateMetrologyReportCommandValidator : AbstractValidator<CreateMetrologyReportCommand>
{
    public CreateMetrologyReportCommandValidator()
    {
        RuleFor(x => x.PeriodicVerificationId)
            .NotEmpty().WithMessage("Periodic verification ID is required");

        RuleFor(x => x.DeviceId)
            .NotEmpty().WithMessage("Device ID is required");

        RuleFor(x => x.Result)
            .IsInEnum().WithMessage("Invalid report result");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required")
            .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters");

        RuleFor(x => x.MeasurementData)
            .MaximumLength(5000).WithMessage("Measurement data must not exceed 5000 characters")
            .When(x => !string.IsNullOrEmpty(x.MeasurementData));

        RuleFor(x => x.Recommendations)
            .MaximumLength(2000).WithMessage("Recommendations must not exceed 2000 characters")
            .When(x => !string.IsNullOrEmpty(x.Recommendations));

        RuleFor(x => x.CreatedByUserId)
            .NotEmpty().WithMessage("Created by user ID is required");
    }
}
