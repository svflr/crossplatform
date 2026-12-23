using IndustrialMaintenanceApi.Contracts;

namespace IndustrialMaintenanceApi.Services.Interfaces;

public interface ITechnicianService
{
    Task<IReadOnlyList<TechnicianResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<TechnicianResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<TechnicianResponse> CreateAsync(TechnicianRequest request, CancellationToken cancellationToken);
    Task<TechnicianResponse> UpdateAsync(int id, TechnicianRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
