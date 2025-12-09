using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.IdentityAccess.Core.DomainEvents;
using MediLogix.src.Modules.IdentityAccess.Core.Entities;

namespace MediLogix.src.Modules.IdentityAccess.Core.Commands;

public sealed class AssignRoleCommandHandler : IRequestHandler<AssignRoleCommand, bool>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;
    private readonly ILogger<AssignRoleCommandHandler> _logger;

    public AssignRoleCommandHandler(
        IDbContextFactory<MediLogixDbContext> contextFactory,
        ILogger<AssignRoleCommandHandler> logger)
    {
        _contextFactory = contextFactory;
        _logger = logger;
    }

    public async Task<bool> Handle(AssignRoleCommand request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var user = await context.Set<User>()
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user == null)
        {
            _logger.LogWarning("User not found: {UserId}", request.UserId);
            return false;
        }

        var role = await context.Set<Role>()
            .FirstOrDefaultAsync(r => r.Id == request.RoleId, cancellationToken);

        if (role == null)
        {
            _logger.LogWarning("Role not found: {RoleId}", request.RoleId);
            return false;
        }

        if (user.UserRoles.Any(ur => ur.RoleId == request.RoleId))
        {
            _logger.LogInformation("User {UserId} already has role {RoleId}", request.UserId, request.RoleId);
            return true;
        }

        var userRole = new UserRole
        {
            UserId = request.UserId,
            RoleId = request.RoleId,
            AssignedAt = DateTime.UtcNow
        };

        user.AddDomainEvent(new RoleAssignedDomainEvent(user.Id, role.Name));

        await context.Set<UserRole>().AddAsync(userRole, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Role {RoleName} assigned to user {Username}", role.Name, user.Username);

        return true;
    }
}
