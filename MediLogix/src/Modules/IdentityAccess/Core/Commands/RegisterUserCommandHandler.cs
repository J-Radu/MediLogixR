using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.IdentityAccess.Core.Contracts;
using MediLogix.src.Modules.IdentityAccess.Core.DomainEvents;
using MediLogix.src.Modules.IdentityAccess.Core.DTOs;
using MediLogix.src.Modules.IdentityAccess.Core.Entities;
using MediLogix.src.Shared.Events.EventBus;
using MediLogix.src.Shared.IntegrationEvents;

namespace MediLogix.src.Modules.IdentityAccess.Core.Commands;

public sealed class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, UserDto>
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IEventBus _eventBus;
    private readonly ILogger<RegisterUserCommandHandler> _logger;

    public RegisterUserCommandHandler(
        IDbContextFactory<MediLogixDbContext> contextFactory,
        IPasswordHasher passwordHasher,
        IEventBus eventBus,
        ILogger<RegisterUserCommandHandler> logger)
    {
        _contextFactory = contextFactory;
        _passwordHasher = passwordHasher;
        _eventBus = eventBus;
        _logger = logger;
    }

    public async Task<UserDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var existingUser = await context.Set<User>()
            .FirstOrDefaultAsync(u => u.Username == request.Username || u.Email == request.Email, cancellationToken);

        if (existingUser != null)
        {
            throw new InvalidOperationException(
                existingUser.Username == request.Username
                    ? "Username already exists"
                    : "Email already exists");
        }

        var passwordHash = _passwordHasher.HashPassword(request.Password);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            Email = request.Email,
            PasswordHash = passwordHash,
            FirstName = request.FirstName,
            LastName = request.LastName,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        user.AddDomainEvent(new UserRegisteredDomainEvent(user.Id, user.Username, user.Email));

        await context.Set<User>().AddAsync(user, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User registered: {Username}", user.Username);

        var integrationEvent = new UserRegisteredIntegrationEvent(
            user.Id,
            user.Username,
            user.Email,
            user.FullName);

        await _eventBus.PublishAsync(integrationEvent, cancellationToken);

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
            Roles = new List<string>()
        };
    }
}
