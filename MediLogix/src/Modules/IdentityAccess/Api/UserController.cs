using MediLogix.src.Modules.IdentityAccess.Core.Commands;
using MediLogix.src.Modules.IdentityAccess.Core.Queries;
using Microsoft.AspNetCore.Authorization;

namespace MediLogix.src.Modules.IdentityAccess.Api;

/// <summary>
/// User management endpoints
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<UserController> _logger;

    public UserController(IMediator mediator, ILogger<UserController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get all users
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var query = new GetAllUsersQuery();
        var users = await _mediator.Send(query, cancellationToken);
        return Ok(users);
    }

    /// <summary>
    /// Get user by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetUserByIdQuery { UserId = id };
        var user = await _mediator.Send(query, cancellationToken);

        if (user == null)
        {
            return NotFound(new { Message = $"User with ID {id} not found" });
        }

        return Ok(user);
    }

    /// <summary>
    /// Assign a role to a user
    /// </summary>
    [HttpPost("{userId:guid}/roles/{roleId:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssignRole(Guid userId, Guid roleId, CancellationToken cancellationToken)
    {
        var command = new AssignRoleCommand
        {
            UserId = userId,
            RoleId = roleId
        };

        var result = await _mediator.Send(command, cancellationToken);

        if (!result)
        {
            return NotFound(new { Message = "User or role not found" });
        }

        _logger.LogInformation("Role {RoleId} assigned to user {UserId}", roleId, userId);

        return Ok(new { Message = "Role assigned successfully" });
    }
}
