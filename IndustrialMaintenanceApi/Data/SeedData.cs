using IndustrialMaintenanceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace IndustrialMaintenanceApi.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        // Заполняем только новую БД; при перезапуске данные пользователя не затираются.
        if (!await db.Database.EnsureCreatedAsync())
            return;

        await using var transaction = await db.Database.BeginTransactionAsync();

        var pump = new Equipment("P-101", "Насос Н-101", "Насосная станция", 4);
        var compressor = new Equipment("C-201", "Компрессор К-201", "Компрессорная", 5);
        var valve = new Equipment("V-301", "Задвижка З-301", "Трубопровод", 2);
        compressor.ChangeCondition(EquipmentStatus.Faulty, 24);

        var technician1 = new Technician("Иван Петров", "Механик", 3, true);
        var technician2 = new Technician("Анна Соколова", "КИПиА", 2, true);
        var technician3 = new Technician("Сергей Орлов", "Электрик", 2, false);

        db.Equipment.AddRange(pump, compressor, valve);
        db.Technicians.AddRange(technician1, technician2, technician3);
        await db.SaveChangesAsync();

        DateTimeOffset now = DateTimeOffset.UtcNow;
        db.MaintenanceTasks.AddRange(
            new MaintenanceTask(pump.Id, technician1.Id, "Проверка подшипников", now.AddDays(7)),
            new MaintenanceTask(compressor.Id, technician1.Id, "Диагностика вибрации", now.AddDays(-1)),
            new MaintenanceTask(valve.Id, technician2.Id, "Проверка герметичности", now.AddDays(2)));

        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
