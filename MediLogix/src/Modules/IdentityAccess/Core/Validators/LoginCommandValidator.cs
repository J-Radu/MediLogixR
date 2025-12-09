using FluentValidation;
using MediLogix.src.Modules.IdentityAccess.Core.Commands;

namespace MediLogix.src.Modules.IdentityAccess.Core.Validators;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.UsernameOrEmail)
            .NotEmpty().WithMessage("Username or email is required");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required");
    }
}
