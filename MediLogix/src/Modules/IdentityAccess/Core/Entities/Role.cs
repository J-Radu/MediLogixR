using MediLogix.src.Shared.Common;

namespace MediLogix.src.Modules.IdentityAccess.Core.Entities;

public sealed class Role : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
