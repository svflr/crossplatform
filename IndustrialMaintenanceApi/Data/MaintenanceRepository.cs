using IndustrialMaintenanceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace IndustrialMaintenanceApi.Data;

public sealed class MaintenanceRepository : IMaintenanceRepository
{
    private readonly AppDbContext _db;

    public MaintenanceRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Equipment>> GetEquipmentAsync(CancellationToken cancellationToken)
    {
        return _db.Equipment.AsNoTracking().OrderBy(item => item.Id).ToListAsync(cancellationToken);
    }

    public Task<Equipment?> FindEquipmentAsync(int id, CancellationToken cancellationToken)
    {
        return _db.Equipment.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
    }

    public Task<bool> InventoryNumberExistsAsync(string number, int exceptId, CancellationToken cancellationToken)
    {
        return _db.Equipment.AnyAsync(item => item.InventoryNumber == number && item.Id != exceptId,
            cancellationToken);
    }

    public void AddEquipment(Equipment equipment) => _db.Equipment.Add(equipment);
    public void RemoveEquipment(Equipment equipment) => _db.Equipment.Remove(equipment);

    public Task<List<Technician>> GetTechniciansAsync(CancellationToken cancellationToken)
    {
        return _db.Technicians.AsNoTracking().OrderBy(item => item.Id).ToListAsync(cancellationToken);
    }

    public Task<Technician?> FindTechnicianAsync(int id, CancellationToken cancellationToken)
    {
        return _db.Technicians.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
    }

    public void AddTechnician(Technician technician) => _db.Technicians.Add(technician);
    public void RemoveTechnician(Technician technician) => _db.Technicians.Remove(technician);

    public Task<List<MaintenanceTask>> GetTasksAsync(CancellationToken cancellationToken)
    {
        return _db.MaintenanceTasks.AsNoTracking().OrderBy(item => item.Id).ToListAsync(cancellationToken);
    }

    // Where и Join транслируются EF Core в SQL. После ToListAsync можно вычислять бизнес-приоритет.
    public Task<List<TaskDetails>> GetTaskDetailsAsync(bool activeOnly, CancellationToken cancellationToken)
    {
        IQueryable<MaintenanceTask> tasks = _db.MaintenanceTasks.AsNoTracking();

        if (activeOnly)
        {
            tasks = tasks.Where(task => task.Status == MaintenanceStatus.Planned ||
                                        task.Status == MaintenanceStatus.InProgress);
        }

        return tasks
            .Join(_db.Equipment.AsNoTracking(),
                task => task.EquipmentId,
                equipment => equipment.Id,
                (task, equipment) => new { Task = task, Equipment = equipment })
            .Join(_db.Technicians.AsNoTracking(),
                row => row.Task.TechnicianId,
                technician => technician.Id,
                (row, technician) => new TaskDetails(row.Task, row.Equipment, technician))
            .ToListAsync(cancellationToken);
    }

    public Task<MaintenanceTask?> FindTaskAsync(int id, CancellationToken cancellationToken)
    {
        return _db.MaintenanceTasks.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
    }

    public Task<int> CountActiveTasksAsync(int technicianId, CancellationToken cancellationToken)
    {
        return _db.MaintenanceTasks
            .Where(item => item.TechnicianId == technicianId)
            .CountAsync(item => item.Status == MaintenanceStatus.Planned ||
                                item.Status == MaintenanceStatus.InProgress, cancellationToken);
    }

    public Task<bool> HasEquipmentTasksAsync(int equipmentId, CancellationToken cancellationToken)
    {
        return _db.MaintenanceTasks.AnyAsync(item => item.EquipmentId == equipmentId, cancellationToken);
    }

    public Task<bool> HasTechnicianTasksAsync(int technicianId, CancellationToken cancellationToken)
    {
        return _db.MaintenanceTasks.AnyAsync(item => item.TechnicianId == technicianId, cancellationToken);
    }

    public void AddTask(MaintenanceTask task) => _db.MaintenanceTasks.Add(task);
    public void RemoveTask(MaintenanceTask task) => _db.MaintenanceTasks.Remove(task);

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _db.SaveChangesAsync(cancellationToken);
    }
}
