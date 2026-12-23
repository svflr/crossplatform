using IndustrialMaintenanceApi.Contracts;
using IndustrialMaintenanceApi.Data;
using IndustrialMaintenanceApi.Models;
using IndustrialMaintenanceApi.Services.Interfaces;

namespace IndustrialMaintenanceApi.Services;

public sealed class ReportService : IReportService
{
    private readonly IMaintenanceRepository _repository;
    private readonly IPriorityService _priorityService;

    public ReportService(IMaintenanceRepository repository, IPriorityService priorityService)
    {
        _repository = repository;
        _priorityService = priorityService;
    }

    // Запрос 1: объединение трех моделей в SQL и расчет актуальной очереди в C#.
    public async Task<IReadOnlyList<ScheduleRow>> GetScheduleAsync(CancellationToken cancellationToken)
    {
        var details = await _repository.GetTaskDetailsAsync(activeOnly: true, cancellationToken);
        DateTimeOffset now = DateTimeOffset.UtcNow;

        return details
            .Select(row =>
            {
                PriorityInfo priority = _priorityService.Calculate(row.Task, row.Equipment, now);
                return new ScheduleRow(row.Task.Id, row.Task.Description, row.Equipment.Id,
                    row.Equipment.Name, row.Equipment.Status, row.Technician.Id,
                    row.Technician.FullName, row.Task.DeadlineUtc, row.Task.Status,
                    priority.Score, priority.Level);
            })
            .OrderByDescending(row => row.PriorityScore)
            .ThenBy(row => row.DeadlineUtc)
            .ThenBy(row => row.TaskId)
            .ToList();
    }

    // Запрос 2: критические активные работы из того же объединения.
    public async Task<IReadOnlyList<ScheduleRow>> GetCriticalTasksAsync(CancellationToken cancellationToken)
    {
        var schedule = await GetScheduleAsync(cancellationToken);

        return schedule
            .Where(row => row.Priority == PriorityLevel.Critical)
            .ToList();
    }

    // Запрос 3: оборудование и его задачи, включая оборудование без задач.
    public async Task<IReadOnlyList<EquipmentSummaryRow>> GetEquipmentSummaryAsync(CancellationToken cancellationToken)
    {
        var equipment = await _repository.GetEquipmentAsync(cancellationToken);
        var tasks = await _repository.GetTasksAsync(cancellationToken);

        return equipment.GroupJoin(tasks,
                item => item.Id,
                task => task.EquipmentId,
                (item, itemTasks) => new EquipmentSummaryRow(
                    item.Id, item.Name, item.Status,
                    itemTasks.Count(),
                    itemTasks.Count(task => task.IsActive()),
                    itemTasks.Count(task => task.Status == MaintenanceStatus.Completed)))
            .OrderBy(row => row.EquipmentId)
            .ToList();
    }

    // Запрос 4: специалисты и количество назначенных активных задач.
    public async Task<IReadOnlyList<TechnicianWorkloadRow>> GetTechnicianWorkloadAsync(CancellationToken cancellationToken)
    {
        var technicians = await _repository.GetTechniciansAsync(cancellationToken);
        var tasks = await _repository.GetTasksAsync(cancellationToken);

        return technicians.GroupJoin(tasks.Where(task => task.IsActive()),
                technician => technician.Id,
                task => task.TechnicianId,
                (technician, activeTasks) => new { Technician = technician, Count = activeTasks.Count() })
            .Select(row => new TechnicianWorkloadRow(row.Technician.Id, row.Technician.FullName,
                row.Technician.Specialization, row.Count, row.Technician.MaxActiveTasks,
                row.Technician.IsAvailable, row.Technician.CanAcceptTask(row.Count)))
            .OrderByDescending(row => row.ActiveTasks)
            .ThenBy(row => row.TechnicianId)
            .ToList();
    }
}
