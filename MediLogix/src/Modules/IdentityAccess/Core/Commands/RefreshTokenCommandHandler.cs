using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.IdentityAccess.Core.Contracts;
using MediLogix.src.Modules.IdentityAccess.Core.DTOs;
using MediLogix.src.Modules.IdentityAccess.Core.Entities;

namespace MediLogix.src.Modules.IdentityAccess.Core.Commands;

public sealed class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, TokenDto>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;
    private readonly ITokenService _tokenService;
    private readonly ILogger<RefreshTokenCommandHandler> _logger;

    public RefreshTokenCommandHandler(
        IDbContextFactory<MediLogixDbContext> contextFactory,
        ITokenService tokenService,
        ILogger<RefreshTokenCommandHandler> logger)
    {
        _contextFactory = contextFactory;
        _tokenService = tokenService;
        _logger = logger;
    }

    public async Task<TokenDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var refreshToken = await context.Set<RefreshToken>()
            .Include(rt => rt.User)
                .ThenInclude(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken, cancellationToken);

        if (refreshToken == null || !refreshToken.IsActive)
        {
            throw new UnauthorizedAccessException("Invalid or expired refresh token");
        }

        var user = refreshToken.User;

        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException("User account is deactivated");
        }

        refreshToken.IsRevoked = true;
        refreshToken.RevokedAt = DateTime.UtcNow;

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        var newAccessToken = _tokenService.GenerateAccessToken(user.Id, user.Username, user.Email, roles);
        var newRefreshToken = _tokenService.GenerateRefreshToken();

        var newRefreshTokenEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = newRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        };

        refreshToken.ReplacedByToken = newRefreshToken;

        await context.Set<RefreshToken>().AddAsync(newRefreshTokenEntity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Refresh token renewed for user: {Username}", user.Username);

        return new TokenDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddHours(1),
            User = new UserDto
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
                Roles = roles
            }
        };
    }
}
