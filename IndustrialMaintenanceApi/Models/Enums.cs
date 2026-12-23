namespace IndustrialMaintenanceApi.Models;

public enum EquipmentStatus
{
    Operational,
    Faulty
}

public enum MaintenanceStatus
{
    Planned,
    InProgress,
    Completed,
    Cancelled
}

public enum PriorityLevel
{
    Inactive,
    Low,
    Medium,
    High,
    Critical
}
