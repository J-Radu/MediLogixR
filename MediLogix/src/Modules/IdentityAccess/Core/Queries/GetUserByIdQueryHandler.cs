using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.IdentityAccess.Core.DTOs;
using MediLogix.src.Modules.IdentityAccess.Core.Entities;

namespace MediLogix.src.Modules.IdentityAccess.Core.Queries;

public sealed class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto?>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;

    public GetUserByIdQueryHandler(IDbContextFactory<MediLogixDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var user = await context.Set<User>()
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user == null)
        {
            return null;
        }

        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = user.FullName,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            LastLoginAt = user.LastLoginAt,
            Roles = user.UserRoles.Select(ur => ur.Role.Name).ToList()
        };
    }
}
