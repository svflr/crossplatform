using IndustrialMaintenanceApi.Contracts;
using IndustrialMaintenanceApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IndustrialMaintenanceApi.Controllers;

[ApiController]
[Route("api/reports")]
public sealed class ReportsController : ControllerBase
{
    private readonly IReportService _service;

    public ReportsController(IReportService service)
    {
        _service = service;
    }

    [HttpGet("schedule")]
    [EndpointSummary("Очередь обслуживания по убыванию приоритета")]
    [ProducesResponseType(typeof(IReadOnlyList<ScheduleRow>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ScheduleRow>>> GetSchedule(CancellationToken cancellationToken)
    {
        return Ok(await _service.GetScheduleAsync(cancellationToken));
    }

    [HttpGet("critical")]
    [EndpointSummary("Активные задачи с критическим приоритетом")]
    [ProducesResponseType(typeof(IReadOnlyList<ScheduleRow>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ScheduleRow>>> GetCriticalTasks(CancellationToken cancellationToken)
    {
        return Ok(await _service.GetCriticalTasksAsync(cancellationToken));
    }

    [HttpGet("equipment-summary")]
    [EndpointSummary("Сводка по оборудованию и задачам")]
    [ProducesResponseType(typeof(IReadOnlyList<EquipmentSummaryRow>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<EquipmentSummaryRow>>> GetEquipmentSummary(CancellationToken cancellationToken)
    {
        return Ok(await _service.GetEquipmentSummaryAsync(cancellationToken));
    }

    [HttpGet("technician-workload")]
    [EndpointSummary("Загрузка специалистов и доступность")]
    [ProducesResponseType(typeof(IReadOnlyList<TechnicianWorkloadRow>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TechnicianWorkloadRow>>> GetTechnicianWorkload(CancellationToken cancellationToken)
    {
        return Ok(await _service.GetTechnicianWorkloadAsync(cancellationToken));
    }
}
