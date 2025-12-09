using FluentValidation;
using MediLogix.src.Modules.IdentityAccess.Core.Commands;

namespace MediLogix.src.Modules.IdentityAccess.Core.Validators;

public sealed class AssignRoleCommandValidator : AbstractValidator<AssignRoleCommand>
{
    public AssignRoleCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.RoleId)
            .NotEmpty().WithMessage("Role ID is required");
    }
}
