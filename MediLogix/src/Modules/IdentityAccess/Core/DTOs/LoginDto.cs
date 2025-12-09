namespace MediLogix.src.Modules.IdentityAccess.Core.DTOs;

public sealed class LoginDto
{
    public string UsernameOrEmail { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
