using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using IndustrialMaintenanceApi.Models;

namespace IndustrialMaintenanceApi.Contracts;

// DTO описывают входные данные. Id генерирует база, а не клиент.
public sealed class EquipmentRequest
{
    [Required, StringLength(40)]
    public string InventoryNumber { get; init; } = string.Empty;

    [Required, StringLength(120)]
    public string Name { get; init; } = string.Empty;

    [Required, StringLength(120)]
    public string Location { get; init; } = string.Empty;

    [Required, Range(1, 5)]
    public int Criticality { get; init; }
}

public sealed class EquipmentConditionRequest
{
    [Required]
    public EquipmentStatus? Status { get; init; }

    [DefaultValue(0), Range(0, int.MaxValue)]
    public int DowntimeHours { get; init; }
}

public sealed class TechnicianRequest
{
    [Required, StringLength(120)]
    public string FullName { get; init; } = string.Empty;

    [Required, StringLength(120)]
    public string Specialization { get; init; } = string.Empty;

    [Required, Range(1, 20)]
    public int MaxActiveTasks { get; init; }

    [DefaultValue(true)]
    public bool IsAvailable { get; init; } = true;
}

public sealed class MaintenanceTaskRequest
{
    [Required, Range(1, int.MaxValue)]
    public int EquipmentId { get; init; }

    [Required, Range(1, int.MaxValue)]
    public int TechnicianId { get; init; }

    [Required, StringLength(500)]
    public string Description { get; init; } = string.Empty;

    [Required]
    public DateTimeOffset? DeadlineUtc { get; init; }
}
