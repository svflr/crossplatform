using IndustrialMaintenanceApi.Contracts;
using IndustrialMaintenanceApi.Models;
using IndustrialMaintenanceApi.Services.Interfaces;

namespace IndustrialMaintenanceApi.Services;

// Сервис не хранит состояние и не обращается к DbContext; допустим Singleton.
public sealed class PriorityService : IPriorityService
{
    public PriorityInfo Calculate(MaintenanceTask task, Equipment equipment, DateTimeOffset now)
    {
        int score = task.CalculatePriority(equipment, now);

        if (!task.IsActive())
        {
            return new PriorityInfo(0, PriorityLevel.Inactive);
        }

        PriorityLevel level = score switch
        {
            >= 80 => PriorityLevel.Critical,
            >= 60 => PriorityLevel.High,
            >= 35 => PriorityLevel.Medium,
            _ => PriorityLevel.Low
        };

        return new PriorityInfo(score, level);
    }
}
