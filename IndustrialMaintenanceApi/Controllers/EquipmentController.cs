using IndustrialMaintenanceApi.Contracts;
using IndustrialMaintenanceApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IndustrialMaintenanceApi.Controllers;

[ApiController]
[Route("api/equipment")]
public sealed class EquipmentController : ControllerBase
{
    private readonly IEquipmentService _service;

    public EquipmentController(IEquipmentService service)
    {
        _service = service;
    }

    [HttpGet]
    [EndpointSummary("Список оборудования")]
    [ProducesResponseType(typeof(IReadOnlyList<EquipmentResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<EquipmentResponse>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _service.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Получить оборудование по ID")]
    [ProducesResponseType(typeof(EquipmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EquipmentResponse>> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        EquipmentResponse? equipment = await _service.GetByIdAsync(id, cancellationToken);

        if (equipment is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Объект не найден",
                Detail = $"Оборудование {id} не найдено.",
                Instance = HttpContext.Request.Path
            });
        }

        return Ok(equipment);
    }

    [HttpPost]
    [EndpointSummary("Добавить оборудование")]
    [ProducesResponseType(typeof(EquipmentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EquipmentResponse>> Create([FromBody] EquipmentRequest request,
        CancellationToken cancellationToken)
    {
        EquipmentResponse equipment = await _service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = equipment.Id }, equipment);
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Изменить оборудование")]
    [ProducesResponseType(typeof(EquipmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EquipmentResponse>> Update([FromRoute] int id, [FromBody] EquipmentRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.UpdateAsync(id, request, cancellationToken));
    }

    [HttpPut("{id:int}/condition")]
    [EndpointSummary("Изменить техническое состояние и простой")]
    [ProducesResponseType(typeof(EquipmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EquipmentResponse>> ChangeCondition([FromRoute] int id,
        [FromBody] EquipmentConditionRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _service.ChangeConditionAsync(id, request, cancellationToken));
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Удалить оборудование")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        await _service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
