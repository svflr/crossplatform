using IndustrialMaintenanceApi.Contracts;
using IndustrialMaintenanceApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IndustrialMaintenanceApi.Controllers;

[ApiController]
[Route("api/technicians")]
public sealed class TechniciansController : ControllerBase
{
    private readonly ITechnicianService _service;

    public TechniciansController(ITechnicianService service)
    {
        _service = service;
    }

    [HttpGet]
    [EndpointSummary("Список специалистов")]
    [ProducesResponseType(typeof(IReadOnlyList<TechnicianResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TechnicianResponse>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _service.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Получить специалиста по ID")]
    [ProducesResponseType(typeof(TechnicianResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TechnicianResponse>> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        TechnicianResponse? technician = await _service.GetByIdAsync(id, cancellationToken);

        if (technician is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Объект не найден",
                Detail = $"Специалист {id} не найден.",
                Instance = HttpContext.Request.Path
            });
        }

        return Ok(technician);
    }

    [HttpPost]
    [EndpointSummary("Добавить специалиста")]
    [ProducesResponseType(typeof(TechnicianResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TechnicianResponse>> Create([FromBody] TechnicianRequest request,
        CancellationToken cancellationToken)
    {
        TechnicianResponse technician = await _service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = technician.Id }, technician);
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Изменить специалиста")]
    [ProducesResponseType(typeof(TechnicianResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TechnicianResponse>> Update([FromRoute] int id, [FromBody] TechnicianRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.UpdateAsync(id, request, cancellationToken));
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Удалить специалиста")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        await _service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
