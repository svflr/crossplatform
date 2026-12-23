namespace IndustrialMaintenanceApi.Models;

public sealed class MaintenanceTask
{
    private MaintenanceTask() { }

    public MaintenanceTask(int equipmentId, int technicianId, string description, DateTimeOffset deadlineUtc)
    {
        Status = MaintenanceStatus.Planned;
        UpdatePlan(equipmentId, technicianId, description, deadlineUtc);
    }

    public int Id { get; private set; }
    public int EquipmentId { get; private set; }
    public int TechnicianId { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public DateTimeOffset DeadlineUtc { get; private set; }
    public MaintenanceStatus Status { get; private set; }

    public bool IsActive()
    {
        return Status == MaintenanceStatus.Planned || Status == MaintenanceStatus.InProgress;
    }

    public void UpdatePlan(int equipmentId, int technicianId, string description, DateTimeOffset deadlineUtc)
    {
        if (Status != MaintenanceStatus.Planned)
        {
            throw new BusinessRuleException("Изменить план можно только у запланированной задачи.");
        }
        if (equipmentId <= 0 || technicianId <= 0)
        {
            throw new DomainValidationException("Укажите оборудование и специалиста.");
        }
        if (string.IsNullOrWhiteSpace(description) || description.Length > 500)
        {
            throw new DomainValidationException("Описание должно содержать от 1 до 500 символов.");
        }
        if (deadlineUtc == default)
        {
            throw new DomainValidationException("Необходимо указать срок выполнения.");
        }

        EquipmentId = equipmentId;
        TechnicianId = technicianId;
        Description = description.Trim();
        DeadlineUtc = deadlineUtc.ToUniversalTime();
    }

    public void Start()
    {
        if (Status != MaintenanceStatus.Planned)
        {
            throw new BusinessRuleException("Начать можно только запланированную задачу.");
        }
        Status = MaintenanceStatus.InProgress;
    }

    public void Complete()
    {
        if (Status != MaintenanceStatus.InProgress)
        {
            throw new BusinessRuleException("Завершить можно только задачу в работе.");
        }
        Status = MaintenanceStatus.Completed;
    }

    public void Cancel()
    {
        if (Status != MaintenanceStatus.Planned)
        {
            throw new BusinessRuleException("Отменить можно только запланированную задачу.");
        }
        Status = MaintenanceStatus.Cancelled;
    }

    // Приоритет рассчитывается по текущим данным, а не хранится в таблице.
    public int CalculatePriority(Equipment equipment, DateTimeOffset now)
    {
        if (!IsActive())
        {
            return 0;
        }

        int score = equipment.Criticality * 10;

        if (equipment.Status == EquipmentStatus.Faulty)
        {
            score += 25;
        }

        if (equipment.DowntimeHours >= 24)
        {
            score += 15;
        }
        else if (equipment.DowntimeHours >= 8)
        {
            score += 8;
        }

        if (DeadlineUtc <= now)
        {
            score += 20;
        }
        else if (DeadlineUtc - now <= TimeSpan.FromDays(3))
        {
            score += 10;
        }

        if (Status == MaintenanceStatus.InProgress)
        {
            score += 5;
        }

        return Math.Min(score, 100);
    }
}
