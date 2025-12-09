namespace MediLogix.src.Modules.IdentityAccess.Core.Commands;

public sealed class AssignRoleCommand : IRequest<bool>
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
}
