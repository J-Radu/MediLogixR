using MediLogix.src.Modules.EmployeeManagement.Core.Commands;
using MediLogix.src.Modules.EmployeeManagement.Core.Queries;

namespace MediLogix.src.Modules.EmployeeManagement.Api;

/// <summary>
/// Employee management endpoints
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<EmployeeController> _logger;

    public EmployeeController(IMediator mediator, ILogger<EmployeeController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get all employees
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var query = new GetAllEmployeesQuery();
        var employees = await _mediator.Send(query, cancellationToken);
        return Ok(employees);
    }

    /// <summary>
    /// Get employee by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetEmployeeByIdQuery(id);
        var employee = await _mediator.Send(query, cancellationToken);

        if (employee == null)
        {
            return NotFound(new { Message = $"Employee with ID {id} not found" });
        }

        return Ok(employee);
    }

    /// <summary>
    /// Create a new employee
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating employee: {Email}", command.Email);

        var employee = await _mediator.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = employee.Id },
            employee);
    }

    /// <summary>
    /// Update an existing employee
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEmployeeCommand command, CancellationToken cancellationToken)
    {
        if (id != command.EmployeeId)
        {
            return BadRequest(new { Message = "Employee ID mismatch" });
        }

        _logger.LogInformation("Updating employee: {EmployeeId}", id);

        var employee = await _mediator.Send(command, cancellationToken);

        if (employee == null)
        {
            return NotFound(new { Message = $"Employee with ID {id} not found" });
        }

        return Ok(employee);
    }

    /// <summary>
    /// Delete an employee
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deleting employee: {EmployeeId}", id);

        var command = new DeleteEmployeeCommand { EmployeeId = id };
        var result = await _mediator.Send(command, cancellationToken);

        if (!result)
        {
            return NotFound(new { Message = $"Employee with ID {id} not found" });
        }

        return NoContent();
    }
}
