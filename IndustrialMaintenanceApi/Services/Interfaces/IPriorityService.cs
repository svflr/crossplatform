using IndustrialMaintenanceApi.Contracts;
using IndustrialMaintenanceApi.Models;

namespace IndustrialMaintenanceApi.Services.Interfaces;

public interface IPriorityService
{
    PriorityInfo Calculate(MaintenanceTask task, Equipment equipment, DateTimeOffset now);
}
