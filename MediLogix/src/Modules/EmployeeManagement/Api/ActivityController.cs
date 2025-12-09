using MediLogix.src.Modules.EmployeeManagement.Core.Commands;
using MediLogix.src.Modules.EmployeeManagement.Core.DTOs;
using MediLogix.src.Modules.EmployeeManagement.Core.Queries;

namespace MediLogix.src.Modules.EmployeeManagement.Api;

/// <summary>
/// Activity management endpoints
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ActivityController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ActivityController> _logger;

    public ActivityController(IMediator mediator, ILogger<ActivityController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get activities for a specific employee
    /// </summary>
    [HttpGet("employee/{employeeId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByEmployeeId(Guid employeeId, CancellationToken cancellationToken)
    {
        var query = new GetEmployeeByIdQuery(employeeId);
        var employee = await _mediator.Send(query, cancellationToken);

        if (employee == null)
        {
            return NotFound(new { Message = $"Employee with ID {employeeId} not found" });
        }

        return Ok(employee.Activities ?? (ICollection<ActivityDto>)new List<ActivityDto>());
    }

    /// <summary>
    /// Create a new activity for an employee
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateActivityCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating activity for employee: {EmployeeId}", command.EmployeeId);

        var activity = await _mediator.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetByEmployeeId),
            new { employeeId = activity.EmployeeId },
            activity);
    }

    /// <summary>
    /// Mark an activity as completed
    /// </summary>
    [HttpPatch("{activityId:guid}/complete")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Complete(Guid activityId, [FromBody] CompleteActivityRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Completing activity: {ActivityId}", activityId);

        var command = new CompleteActivityCommand
        {
            ActivityId = activityId,
            IsSuccessful = request.IsSuccessful,
            Notes = request.Notes
        };

        var result = await _mediator.Send(command, cancellationToken);

        if (!result)
        {
            return NotFound(new { Message = $"Activity with ID {activityId} not found" });
        }

        return Ok(new { Message = "Activity completed successfully" });
    }
}

/// <summary>
/// Request model for completing an activity
/// </summary>
public sealed class CompleteActivityRequest
{
    public bool IsSuccessful { get; set; }
    public string? Notes { get; set; }
}
