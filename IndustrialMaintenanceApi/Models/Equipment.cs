namespace IndustrialMaintenanceApi.Models;

public sealed class Equipment
{
    // Конструктор для Entity Framework Core.
    private Equipment() { }

    public Equipment(string inventoryNumber, string name, string location, int criticality)
    {
        UpdateDetails(inventoryNumber, name, location, criticality);
        Status = EquipmentStatus.Operational;
    }

    public int Id { get; private set; }
    public string InventoryNumber { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Location { get; private set; } = string.Empty;
    public int Criticality { get; private set; }
    public EquipmentStatus Status { get; private set; }
    public int DowntimeHours { get; private set; }

    public void UpdateDetails(string inventoryNumber, string name, string location, int criticality)
    {
        if (string.IsNullOrWhiteSpace(inventoryNumber) || inventoryNumber.Length > 40)
        {
            throw new DomainValidationException("Инвентарный номер должен содержать от 1 до 40 символов.");
        }
        if (string.IsNullOrWhiteSpace(name) || name.Length > 120)
        {
            throw new DomainValidationException("Название должно содержать от 1 до 120 символов.");
        }
        if (string.IsNullOrWhiteSpace(location) || location.Length > 120)
        {
            throw new DomainValidationException("Местоположение должно содержать от 1 до 120 символов.");
        }
        if (criticality < 1 || criticality > 5)
        {
            throw new DomainValidationException("Критичность должна быть от 1 до 5.");
        }

        InventoryNumber = inventoryNumber.Trim().ToUpperInvariant();
        Name = name.Trim();
        Location = location.Trim();
        Criticality = criticality;
    }

    public void ChangeCondition(EquipmentStatus status, int downtimeHours)
    {
        if (!Enum.IsDefined(status) || downtimeHours < 0)
        {
            throw new DomainValidationException("Некорректное состояние или время простоя.");
        }
        if (status == EquipmentStatus.Operational && downtimeHours != 0)
        {
            throw new BusinessRuleException("У исправного оборудования простой должен быть равен нулю.");
        }

        Status = status;
        DowntimeHours = downtimeHours;
    }
}
