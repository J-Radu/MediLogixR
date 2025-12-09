using MediLogix.src.Modules.IdentityAccess.Core.DTOs;

namespace MediLogix.src.Modules.IdentityAccess.Core.Commands;

public sealed class RegisterUserCommand : IRequest<UserDto>
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}
