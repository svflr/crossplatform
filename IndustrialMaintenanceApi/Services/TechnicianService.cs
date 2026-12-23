using IndustrialMaintenanceApi.Contracts;
using IndustrialMaintenanceApi.Data;
using IndustrialMaintenanceApi.Models;
using IndustrialMaintenanceApi.Services.Interfaces;

namespace IndustrialMaintenanceApi.Services;

public sealed class TechnicianService : ITechnicianService
{
    private readonly IMaintenanceRepository _repository;

    public TechnicianService(IMaintenanceRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<TechnicianResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var technicians = await _repository.GetTechniciansAsync(cancellationToken);
        return technicians.Select(ToResponse).ToList();
    }

    public async Task<TechnicianResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        Technician? technician = await _repository.FindTechnicianAsync(id, cancellationToken);
        return technician is null ? null : ToResponse(technician);
    }

    public async Task<TechnicianResponse> CreateAsync(TechnicianRequest request, CancellationToken cancellationToken)
    {
        var technician = new Technician(request.FullName, request.Specialization,
            request.MaxActiveTasks, request.IsAvailable);

        _repository.AddTechnician(technician);
        await _repository.SaveChangesAsync(cancellationToken);
        return ToResponse(technician);
    }

    public async Task<TechnicianResponse> UpdateAsync(int id, TechnicianRequest request,
        CancellationToken cancellationToken)
    {
        Technician technician = await GetRequiredTechnicianAsync(id, cancellationToken);
        int activeTasks = await _repository.CountActiveTasksAsync(id, cancellationToken);

        if (request.MaxActiveTasks < activeTasks)
        {
            throw new BusinessRuleException("Лимит не может быть меньше количества уже назначенных активных задач.");
        }

        technician.UpdateProfile(request.FullName, request.Specialization,
            request.MaxActiveTasks, request.IsAvailable);

        await _repository.SaveChangesAsync(cancellationToken);
        return ToResponse(technician);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        Technician technician = await GetRequiredTechnicianAsync(id, cancellationToken);

        if (await _repository.HasTechnicianTasksAsync(id, cancellationToken))
        {
            throw new BusinessRuleException("Нельзя удалить специалиста, у которого существуют задачи.");
        }

        _repository.RemoveTechnician(technician);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    private async Task<Technician> GetRequiredTechnicianAsync(int id, CancellationToken cancellationToken)
    {
        return await _repository.FindTechnicianAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException($"Специалист {id} не найден.");
    }

    private static TechnicianResponse ToResponse(Technician technician)
    {
        return new TechnicianResponse(technician.Id, technician.FullName, technician.Specialization,
            technician.MaxActiveTasks, technician.IsAvailable);
    }
}
