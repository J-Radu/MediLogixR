using MediLogix.src.Modules.IdentityAccess.Core.DTOs;

namespace MediLogix.src.Modules.IdentityAccess.Core.Commands;

public sealed class LoginCommand : IRequest<TokenDto>
{
    public string UsernameOrEmail { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
