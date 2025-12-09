namespace MediLogix.src.Modules.IdentityAccess.Core.Contracts;

public interface IPasswordHasher
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string passwordHash);
}
