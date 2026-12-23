namespace IndustrialMaintenanceApi.Models;

public sealed class EntityNotFoundException : Exception
{
    public EntityNotFoundException(string message) : base(message) { }
}

public sealed class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message) { }
}

// Некорректные данные предметной области (не HTTP-статус).
public sealed class DomainValidationException : Exception
{
    public DomainValidationException(string message) : base(message) { }
}
