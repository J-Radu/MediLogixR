using FluentValidation;
using MediLogix.src.Modules.IdentityAccess.Core.Commands;

namespace MediLogix.src.Modules.IdentityAccess.Core.Validators;

public sealed class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("Refresh token is required");
    }
}
