namespace MediLogix.src.Modules.IdentityAccess.Core.Contracts;

public interface ITokenService
{
    string GenerateAccessToken(Guid userId, string username, string email, List<string> roles);
    string GenerateRefreshToken();
}
