using MediLogix.src.Modules.Compliance.Core.Commands;
using MediLogix.src.Modules.Compliance.Core.Queries;
using Microsoft.AspNetCore.Authorization;

namespace MediLogix.src.Modules.Compliance.Api;

/// <summary>
/// Periodic verification management endpoints
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VerificationController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<VerificationController> _logger;

    public VerificationController(IMediator mediator, ILogger<VerificationController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get all verifications
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var query = new GetAllVerificationsQuery();
        var verifications = await _mediator.Send(query, cancellationToken);
        return Ok(verifications);
    }

    /// <summary>
    /// Get verifications for a specific device
    /// </summary>
    [HttpGet("device/{deviceId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByDevice(Guid deviceId, CancellationToken cancellationToken)
    {
        var query = new GetVerificationsByDeviceQuery { DeviceId = deviceId };
        var verifications = await _mediator.Send(query, cancellationToken);
        return Ok(verifications);
    }

    /// <summary>
    /// Schedule a new verification
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Technician")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Schedule([FromBody] ScheduleVerificationCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Scheduling verification for device {DeviceId}", command.DeviceId);

        var verification = await _mediator.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetByDevice),
            new { deviceId = verification.DeviceId },
            verification);
    }

    /// <summary>
    /// Complete a verification
    /// </summary>
    [HttpPatch("{verificationId:guid}/complete")]
    [Authorize(Roles = "Admin,Technician")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Complete(Guid verificationId, [FromBody] CompleteVerificationRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Completing verification {VerificationId}", verificationId);

        var command = new CompleteVerificationCommand
        {
            VerificationId = verificationId,
            PerformedByUserId = request.PerformedByUserId,
            Notes = request.Notes
        };

        var result = await _mediator.Send(command, cancellationToken);

        if (!result)
        {
            return NotFound(new { Message = $"Verification {verificationId} not found" });
        }

        return Ok(new { Message = "Verification completed successfully" });
    }
}

/// <summary>
/// Request model for completing a verification
/// </summary>
public sealed class CompleteVerificationRequest
{
    public Guid PerformedByUserId { get; set; }
    public string? Notes { get; set; }
}
