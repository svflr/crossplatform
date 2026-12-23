using IndustrialMaintenanceApi.Models;

namespace IndustrialMaintenanceApi.Contracts;

// Внешние DTO: не передаем EF-сущности в HTTP-ответы.
public sealed record EquipmentResponse(
    int Id,
    string InventoryNumber,
    string Name,
    string Location,
    int Criticality,
    EquipmentStatus Status,
    int DowntimeHours);

public sealed record TechnicianResponse(
    int Id,
    string FullName,
    string Specialization,
    int MaxActiveTasks,
    bool IsAvailable);

public sealed record PriorityInfo(int Score, PriorityLevel Level);

public sealed record MaintenanceTaskResponse(
    int Id,
    int EquipmentId,
    int TechnicianId,
    string Description,
    DateTimeOffset DeadlineUtc,
    MaintenanceStatus Status,
    int PriorityScore,
    PriorityLevel Priority);

public sealed record ScheduleRow(
    int TaskId,
    string Description,
    int EquipmentId,
    string EquipmentName,
    EquipmentStatus EquipmentStatus,
    int TechnicianId,
    string TechnicianName,
    DateTimeOffset DeadlineUtc,
    MaintenanceStatus Status,
    int PriorityScore,
    PriorityLevel Priority);

public sealed record EquipmentSummaryRow(
    int EquipmentId,
    string EquipmentName,
    EquipmentStatus Status,
    int TotalTasks,
    int ActiveTasks,
    int CompletedTasks);

public sealed record TechnicianWorkloadRow(
    int TechnicianId,
    string TechnicianName,
    string Specialization,
    int ActiveTasks,
    int MaxActiveTasks,
    bool IsAvailable,
    bool CanAcceptTask);
