using IndustrialMaintenanceApi.Models;

namespace IndustrialMaintenanceApi.Data;

// Контракт доступа к данным: сервисам не нужно знать, каким способом хранятся записи.
public interface IMaintenanceRepository
{
    Task<List<Equipment>> GetEquipmentAsync(CancellationToken cancellationToken);
    Task<Equipment?> FindEquipmentAsync(int id, CancellationToken cancellationToken);
    Task<bool> InventoryNumberExistsAsync(string number, int exceptId, CancellationToken cancellationToken);
    void AddEquipment(Equipment equipment);
    void RemoveEquipment(Equipment equipment);

    Task<List<Technician>> GetTechniciansAsync(CancellationToken cancellationToken);
    Task<Technician?> FindTechnicianAsync(int id, CancellationToken cancellationToken);
    void AddTechnician(Technician technician);
    void RemoveTechnician(Technician technician);

    Task<List<MaintenanceTask>> GetTasksAsync(CancellationToken cancellationToken);
    Task<List<TaskDetails>> GetTaskDetailsAsync(bool activeOnly, CancellationToken cancellationToken);
    Task<MaintenanceTask?> FindTaskAsync(int id, CancellationToken cancellationToken);
    Task<int> CountActiveTasksAsync(int technicianId, CancellationToken cancellationToken);
    Task<bool> HasEquipmentTasksAsync(int equipmentId, CancellationToken cancellationToken);
    Task<bool> HasTechnicianTasksAsync(int technicianId, CancellationToken cancellationToken);
    void AddTask(MaintenanceTask task);
    void RemoveTask(MaintenanceTask task);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
