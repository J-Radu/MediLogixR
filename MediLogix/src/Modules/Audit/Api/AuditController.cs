using MediLogix.src.Modules.Audit.Core.Queries;
using Microsoft.AspNetCore.Authorization;

namespace MediLogix.src.Modules.Audit.Api;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AuditController(IMediator mediator, ILogger<AuditController> logger) : ControllerBase
{
    /// <summary>
    /// Get recent audit logs
    /// </summary>
    [HttpGet("recent")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRecent([FromQuery] int count = 50, CancellationToken cancellationToken = default)
    {
        var query = new GetRecentAuditLogsQuery { Count = count };
        var logs = await mediator.Send(query, cancellationToken);
        return Ok(logs);
    }

    /// <summary>
    /// Get audit logs with filters
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFiltered(
        [FromQuery] string? eventType,
        [FromQuery] string? sourceModule,
        [FromQuery] Guid? userId,
        [FromQuery] Guid? entityId,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] int? take,
        [FromQuery] int? skip,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAuditLogsQuery
        {
            EventType = eventType,
            SourceModule = sourceModule,
            UserId = userId,
            EntityId = entityId,
            StartDate = startDate,
            EndDate = endDate,
            Take = take ?? 100,
            Skip = skip ?? 0
        };

        var logs = await mediator.Send(query, cancellationToken);

        logger.LogInformation("Retrieved {Count} audit logs with filters", logs.Count);

        return Ok(logs);
    }

    /// <summary>
    /// Get audit logs for a specific entity
    /// </summary>
    [HttpGet("entity/{entityId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByEntity(Guid entityId, CancellationToken cancellationToken = default)
    {
        var query = new GetAuditLogsQuery
        {
            EntityId = entityId,
            Take = 100
        };

        var logs = await mediator.Send(query, cancellationToken);
        return Ok(logs);
    }

    /// <summary>
    /// Get audit logs for a specific user
    /// </summary>
    [HttpGet("user/{userId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByUser(Guid userId, CancellationToken cancellationToken = default)
    {
        var query = new GetAuditLogsQuery
        {
            UserId = userId,
            Take = 100
        };

        var logs = await mediator.Send(query, cancellationToken);
        return Ok(logs);
    }

    /// <summary>
    /// Get audit logs for a specific module
    /// </summary>
    [HttpGet("module/{moduleName}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByModule(string moduleName, CancellationToken cancellationToken = default)
    {
        var query = new GetAuditLogsQuery
        {
            SourceModule = moduleName,
            Take = 100
        };

        var logs = await mediator.Send(query, cancellationToken);
        return Ok(logs);
    }
}
