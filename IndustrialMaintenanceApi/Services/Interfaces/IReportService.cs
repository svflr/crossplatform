using IndustrialMaintenanceApi.Contracts;

namespace IndustrialMaintenanceApi.Services.Interfaces;

public interface IReportService
{
    Task<IReadOnlyList<ScheduleRow>> GetScheduleAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<ScheduleRow>> GetCriticalTasksAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<EquipmentSummaryRow>> GetEquipmentSummaryAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<TechnicianWorkloadRow>> GetTechnicianWorkloadAsync(CancellationToken cancellationToken);
}
