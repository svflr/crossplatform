using IndustrialMaintenanceApi.Contracts;

namespace IndustrialMaintenanceApi.Services.Interfaces;

public interface IEquipmentService
{
    Task<IReadOnlyList<EquipmentResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<EquipmentResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<EquipmentResponse> CreateAsync(EquipmentRequest request, CancellationToken cancellationToken);
    Task<EquipmentResponse> UpdateAsync(int id, EquipmentRequest request, CancellationToken cancellationToken);
    Task<EquipmentResponse> ChangeConditionAsync(int id, EquipmentConditionRequest request,
        CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
