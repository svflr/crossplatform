using IndustrialMaintenanceApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace IndustrialMaintenanceApi.Controllers;

// Преобразование ошибок предметной области в HTTP-ответы выполняется в слое API.
public sealed class ApiExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        int? status = context.Exception switch
        {
            EntityNotFoundException => StatusCodes.Status404NotFound,
            BusinessRuleException => StatusCodes.Status409Conflict,
            DomainValidationException => StatusCodes.Status400BadRequest,
            DbUpdateException { InnerException: SqliteException { SqliteErrorCode: 19 } }
                => StatusCodes.Status409Conflict,
            _ => null
        };

        if (status is null)
        {
            return; // Неизвестную ошибку обработает стандартный обработчик 500.
        }

        string detail = context.Exception is DbUpdateException
            ? "Операция нарушает ограничение целостности базы данных."
            : context.Exception.Message;

        context.Result = new ObjectResult(new ProblemDetails
        {
            Status = status,
            Title = status switch
            {
                400 => "Некорректные данные",
                404 => "Объект не найден",
                _ => "Конфликт с текущим состоянием данных"
            },
            Detail = detail,
            Instance = context.HttpContext.Request.Path
        })
        {
            StatusCode = status
        };
        context.ExceptionHandled = true;
    }
}
