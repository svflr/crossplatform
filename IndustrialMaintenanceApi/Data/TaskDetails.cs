using IndustrialMaintenanceApi.Models;

namespace IndustrialMaintenanceApi.Data;

// Результат LINQ-объединения, а не отдельная сущность (таблица в БД не создается).
public sealed record TaskDetails(MaintenanceTask Task, Equipment Equipment, Technician Technician);
