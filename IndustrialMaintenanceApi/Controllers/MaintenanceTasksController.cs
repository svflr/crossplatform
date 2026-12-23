using IndustrialMaintenanceApi.Contracts;
using IndustrialMaintenanceApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IndustrialMaintenanceApi.Controllers;

[ApiController]
[Route("api/tasks")]
public sealed class MaintenanceTasksController : ControllerBase
{
    private readonly IMaintenanceTaskService _service;

    public MaintenanceTasksController(IMaintenanceTaskService service)
    {
        _service = service;
    }

    [HttpGet]
    [EndpointSummary("Список задач с актуальным приоритетом")]
    [ProducesResponseType(typeof(IReadOnlyList<MaintenanceTaskResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MaintenanceTaskResponse>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _service.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Получить задачу по ID")]
    [ProducesResponseType(typeof(MaintenanceTaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MaintenanceTaskResponse>> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        MaintenanceTaskResponse? task = await _service.GetByIdAsync(id, cancellationToken);

        if (task is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Объект не найден",
                Detail = $"Задача {id} не найдена.",
                Instance = HttpContext.Request.Path
            });
        }

        return Ok(task);
    }

    [HttpPost]
    [EndpointSummary("Запланировать обслуживание")]
    [ProducesResponseType(typeof(MaintenanceTaskResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MaintenanceTaskResponse>> Create([FromBody] MaintenanceTaskRequest request,
        CancellationToken cancellationToken)
    {
        MaintenanceTaskResponse task = await _service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Изменить план задачи")]
    [ProducesResponseType(typeof(MaintenanceTaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MaintenanceTaskResponse>> Update([FromRoute] int id, [FromBody] MaintenanceTaskRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.UpdateAsync(id, request, cancellationToken));
    }

    [HttpPost("{id:int}/start")]
    [EndpointSummary("Начать обслуживание")]
    [ProducesResponseType(typeof(MaintenanceTaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MaintenanceTaskResponse>> Start([FromRoute] int id,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.StartAsync(id, cancellationToken));
    }

    [HttpPost("{id:int}/complete")]
    [EndpointSummary("Завершить обслуживание")]
    [ProducesResponseType(typeof(MaintenanceTaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MaintenanceTaskResponse>> Complete([FromRoute] int id,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.CompleteAsync(id, cancellationToken));
    }

    [HttpPost("{id:int}/cancel")]
    [EndpointSummary("Отменить запланированную задачу")]
    [ProducesResponseType(typeof(MaintenanceTaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MaintenanceTaskResponse>> Cancel([FromRoute] int id,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.CancelAsync(id, cancellationToken));
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Удалить задачу")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        await _service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
