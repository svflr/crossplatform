using IndustrialMaintenanceApi.Contracts;
using IndustrialMaintenanceApi.Data;
using IndustrialMaintenanceApi.Models;
using IndustrialMaintenanceApi.Services.Interfaces;

namespace IndustrialMaintenanceApi.Services;

public sealed class MaintenanceTaskService : IMaintenanceTaskService
{
    private readonly IMaintenanceRepository _repository;
    private readonly IPriorityService _priorityService;

    public MaintenanceTaskService(IMaintenanceRepository repository, IPriorityService priorityService)
    {
        _repository = repository;
        _priorityService = priorityService;
    }

    public async Task<IReadOnlyList<MaintenanceTaskResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var details = await _repository.GetTaskDetailsAsync(activeOnly: false, cancellationToken);
        DateTimeOffset now = DateTimeOffset.UtcNow;

        return details
            .Select(row => ToResponse(row.Task, row.Equipment, now))
            .OrderByDescending(task => task.PriorityScore)
            .ThenBy(task => task.DeadlineUtc)
            .ThenBy(task => task.Id)
            .ToList();
    }

    public async Task<MaintenanceTaskResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        MaintenanceTask? task = await _repository.FindTaskAsync(id, cancellationToken);

        if (task is null)
        {
            return null;
        }

        Equipment equipment = await GetRequiredEquipmentAsync(task.EquipmentId, cancellationToken);
        return ToResponse(task, equipment, DateTimeOffset.UtcNow);
    }

    public async Task<MaintenanceTaskResponse> CreateAsync(MaintenanceTaskRequest request,
        CancellationToken cancellationToken)
    {
        Equipment equipment = await GetRequiredEquipmentAsync(request.EquipmentId, cancellationToken);
        await EnsureTechnicianCanAcceptAsync(request.TechnicianId, cancellationToken);

        var task = new MaintenanceTask(request.EquipmentId, request.TechnicianId,
            request.Description, GetDeadline(request));

        _repository.AddTask(task);
        await _repository.SaveChangesAsync(cancellationToken);
        return ToResponse(task, equipment, DateTimeOffset.UtcNow);
    }

    public async Task<MaintenanceTaskResponse> UpdateAsync(int id, MaintenanceTaskRequest request,
        CancellationToken cancellationToken)
    {
        MaintenanceTask task = await GetRequiredTaskAsync(id, cancellationToken);
        Equipment equipment = await GetRequiredEquipmentAsync(request.EquipmentId, cancellationToken);

        if (request.TechnicianId != task.TechnicianId)
        {
            await EnsureTechnicianCanAcceptAsync(request.TechnicianId, cancellationToken);
        }

        task.UpdatePlan(request.EquipmentId, request.TechnicianId, request.Description, GetDeadline(request));

        await _repository.SaveChangesAsync(cancellationToken);
        return ToResponse(task, equipment, DateTimeOffset.UtcNow);
    }

    public async Task<MaintenanceTaskResponse> StartAsync(int id, CancellationToken cancellationToken)
    {
        MaintenanceTask task = await GetRequiredTaskAsync(id, cancellationToken);
        Technician technician = await GetRequiredTechnicianAsync(task.TechnicianId, cancellationToken);

        if (!technician.IsAvailable)
        {
            throw new BusinessRuleException("Назначенный специалист сейчас недоступен.");
        }

        task.Start();
        return await SaveAndBuildResponseAsync(task, cancellationToken);
    }

    public async Task<MaintenanceTaskResponse> CompleteAsync(int id, CancellationToken cancellationToken)
    {
        MaintenanceTask task = await GetRequiredTaskAsync(id, cancellationToken);
        task.Complete();
        return await SaveAndBuildResponseAsync(task, cancellationToken);
    }

    public async Task<MaintenanceTaskResponse> CancelAsync(int id, CancellationToken cancellationToken)
    {
        MaintenanceTask task = await GetRequiredTaskAsync(id, cancellationToken);
        task.Cancel();
        return await SaveAndBuildResponseAsync(task, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        MaintenanceTask task = await GetRequiredTaskAsync(id, cancellationToken);

        if (task.Status == MaintenanceStatus.InProgress)
        {
            throw new BusinessRuleException("Нельзя удалить задачу в работе.");
        }

        _repository.RemoveTask(task);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    private static DateTimeOffset GetDeadline(MaintenanceTaskRequest request)
    {
        return request.DeadlineUtc
            ?? throw new DomainValidationException("Необходимо указать срок выполнения.");
    }

    private async Task<MaintenanceTask> GetRequiredTaskAsync(int id, CancellationToken cancellationToken)
    {
        return await _repository.FindTaskAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException($"Задача {id} не найдена.");
    }

    private async Task<Equipment> GetRequiredEquipmentAsync(int id, CancellationToken cancellationToken)
    {
        return await _repository.FindEquipmentAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException($"Оборудование {id} не найдено.");
    }

    private async Task<Technician> GetRequiredTechnicianAsync(int id, CancellationToken cancellationToken)
    {
        return await _repository.FindTechnicianAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException($"Специалист {id} не найден.");
    }

    private async Task EnsureTechnicianCanAcceptAsync(int technicianId, CancellationToken cancellationToken)
    {
        Technician technician = await GetRequiredTechnicianAsync(technicianId, cancellationToken);
        int activeTasks = await _repository.CountActiveTasksAsync(technicianId, cancellationToken);

        if (!technician.CanAcceptTask(activeTasks))
        {
            throw new BusinessRuleException("Специалист недоступен или достиг лимита активных задач.");
        }
    }

    private async Task<MaintenanceTaskResponse> SaveAndBuildResponseAsync(MaintenanceTask task,
        CancellationToken cancellationToken)
    {
        Equipment equipment = await GetRequiredEquipmentAsync(task.EquipmentId, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
        return ToResponse(task, equipment, DateTimeOffset.UtcNow);
    }

    private MaintenanceTaskResponse ToResponse(MaintenanceTask task, Equipment equipment, DateTimeOffset now)
    {
        PriorityInfo priority = _priorityService.Calculate(task, equipment, now);

        return new MaintenanceTaskResponse(task.Id, task.EquipmentId, task.TechnicianId,
            task.Description, task.DeadlineUtc, task.Status, priority.Score, priority.Level);
    }
}
