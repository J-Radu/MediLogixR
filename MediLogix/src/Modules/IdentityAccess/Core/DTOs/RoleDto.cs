namespace MediLogix.src.Modules.IdentityAccess.Core.DTOs;

public sealed class RoleDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
