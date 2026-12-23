using IndustrialMaintenanceApi.Contracts;
using IndustrialMaintenanceApi.Data;
using IndustrialMaintenanceApi.Models;
using IndustrialMaintenanceApi.Services.Interfaces;

namespace IndustrialMaintenanceApi.Services;

public sealed class EquipmentService : IEquipmentService
{
    private readonly IMaintenanceRepository _repository;

    public EquipmentService(IMaintenanceRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<EquipmentResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var equipment = await _repository.GetEquipmentAsync(cancellationToken);
        return equipment.Select(ToResponse).ToList();
    }

    public async Task<EquipmentResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        Equipment? equipment = await _repository.FindEquipmentAsync(id, cancellationToken);
        return equipment is null ? null : ToResponse(equipment);
    }

    public async Task<EquipmentResponse> CreateAsync(EquipmentRequest request, CancellationToken cancellationToken)
    {
        var equipment = new Equipment(request.InventoryNumber, request.Name, request.Location,
            request.Criticality);

        await EnsureUniqueInventoryNumberAsync(equipment, cancellationToken);
        _repository.AddEquipment(equipment);
        await _repository.SaveChangesAsync(cancellationToken);
        return ToResponse(equipment);
    }

    public async Task<EquipmentResponse> UpdateAsync(int id, EquipmentRequest request,
        CancellationToken cancellationToken)
    {
        Equipment equipment = await GetRequiredEquipmentAsync(id, cancellationToken);

        equipment.UpdateDetails(request.InventoryNumber, request.Name, request.Location,
            request.Criticality);

        await EnsureUniqueInventoryNumberAsync(equipment, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
        return ToResponse(equipment);
    }

    public async Task<EquipmentResponse> ChangeConditionAsync(int id, EquipmentConditionRequest request,
        CancellationToken cancellationToken)
    {
        Equipment equipment = await GetRequiredEquipmentAsync(id, cancellationToken);

        EquipmentStatus status = request.Status
            ?? throw new DomainValidationException("Укажите состояние оборудования.");
        equipment.ChangeCondition(status, request.DowntimeHours);

        await _repository.SaveChangesAsync(cancellationToken);
        return ToResponse(equipment);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        Equipment equipment = await GetRequiredEquipmentAsync(id, cancellationToken);

        if (await _repository.HasEquipmentTasksAsync(id, cancellationToken))
        {
            throw new BusinessRuleException("Нельзя удалить оборудование, для которого существуют задачи.");
        }

        _repository.RemoveEquipment(equipment);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    private async Task<Equipment> GetRequiredEquipmentAsync(int id, CancellationToken cancellationToken)
    {
        return await _repository.FindEquipmentAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException($"Оборудование {id} не найдено.");
    }

    private async Task EnsureUniqueInventoryNumberAsync(Equipment equipment, CancellationToken cancellationToken)
    {
        bool exists = await _repository.InventoryNumberExistsAsync(equipment.InventoryNumber, equipment.Id,
            cancellationToken);

        if (exists)
        {
            throw new BusinessRuleException("Оборудование с таким инвентарным номером уже существует.");
        }
    }

    private static EquipmentResponse ToResponse(Equipment equipment)
    {
        return new EquipmentResponse(equipment.Id, equipment.InventoryNumber, equipment.Name,
            equipment.Location, equipment.Criticality, equipment.Status, equipment.DowntimeHours);
    }
}
