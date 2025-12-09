using MediLogix.src.Modules.IdentityAccess.Core.DTOs;

namespace MediLogix.src.Modules.IdentityAccess.Core.Commands;

public sealed class RefreshTokenCommand : IRequest<TokenDto>
{
    public string RefreshToken { get; set; } = string.Empty;
}
