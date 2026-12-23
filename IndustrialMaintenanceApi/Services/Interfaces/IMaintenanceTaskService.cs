using IndustrialMaintenanceApi.Contracts;

namespace IndustrialMaintenanceApi.Services.Interfaces;

public interface IMaintenanceTaskService
{
    Task<IReadOnlyList<MaintenanceTaskResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<MaintenanceTaskResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<MaintenanceTaskResponse> CreateAsync(MaintenanceTaskRequest request, CancellationToken cancellationToken);
    Task<MaintenanceTaskResponse> UpdateAsync(int id, MaintenanceTaskRequest request, CancellationToken cancellationToken);
    Task<MaintenanceTaskResponse> StartAsync(int id, CancellationToken cancellationToken);
    Task<MaintenanceTaskResponse> CompleteAsync(int id, CancellationToken cancellationToken);
    Task<MaintenanceTaskResponse> CancelAsync(int id, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
