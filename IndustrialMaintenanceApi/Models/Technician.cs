namespace IndustrialMaintenanceApi.Models;

public sealed class Technician
{
    private Technician() { }

    public Technician(string fullName, string specialization, int maxActiveTasks, bool isAvailable)
    {
        UpdateProfile(fullName, specialization, maxActiveTasks, isAvailable);
    }

    public int Id { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string Specialization { get; private set; } = string.Empty;
    public int MaxActiveTasks { get; private set; }
    public bool IsAvailable { get; private set; }

    public void UpdateProfile(string fullName, string specialization, int maxActiveTasks, bool isAvailable)
    {
        if (string.IsNullOrWhiteSpace(fullName) || fullName.Length > 120)
        {
            throw new DomainValidationException("ФИО должно содержать от 1 до 120 символов.");
        }
        if (string.IsNullOrWhiteSpace(specialization) || specialization.Length > 120)
        {
            throw new DomainValidationException("Специализация должна содержать от 1 до 120 символов.");
        }
        if (maxActiveTasks < 1 || maxActiveTasks > 20)
        {
            throw new DomainValidationException("Максимум активных задач должен быть от 1 до 20.");
        }

        FullName = fullName.Trim();
        Specialization = specialization.Trim();
        MaxActiveTasks = maxActiveTasks;
        IsAvailable = isAvailable;
    }

    public bool CanAcceptTask(int activeTaskCount)
    {
        return IsAvailable && activeTaskCount < MaxActiveTasks;
    }
}
