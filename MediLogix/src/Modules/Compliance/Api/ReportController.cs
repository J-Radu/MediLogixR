using MediLogix.src.Modules.Compliance.Core.Commands;
using Microsoft.AspNetCore.Authorization;

namespace MediLogix.src.Modules.Compliance.Api;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ReportController> _logger;

    public ReportController(IMediator mediator, ILogger<ReportController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Create a metrology report after verification completion
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Technician")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateMetrologyReportCommand command, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Creating metrology report for verification {VerificationId}", command.PeriodicVerificationId);

            var report = await _mediator.Send(command, cancellationToken);

            return CreatedAtAction(
                nameof(Create),
                new { id = report.Id },
                report);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }
}
