using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace TiendaOptativa.Api.Filters;

/// <summary>
/// Convierte errores de la base de datos en respuestas { "detail": "..." }
/// con el código HTTP correcto, en lugar de un 500 genérico.
/// </summary>
public class ApiExceptionFilter : IExceptionFilter
{
    private readonly ILogger<ApiExceptionFilter> _logger;

    public ApiExceptionFilter(ILogger<ApiExceptionFilter> logger) => _logger = logger;

    public void OnException(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "Error no controlado en {Path}", context.HttpContext.Request.Path);

        var (status, detail) = context.Exception switch
        {
            DbUpdateException { InnerException: PostgresException pg } => pg.SqlState switch
            {
                PostgresErrorCodes.UniqueViolation =>
                    (StatusCodes.Status409Conflict, "Ya existe un registro con ese valor único."),
                PostgresErrorCodes.ForeignKeyViolation =>
                    (StatusCodes.Status400BadRequest, "Referencia a un registro que no existe."),
                PostgresErrorCodes.CheckViolation =>
                    (StatusCodes.Status400BadRequest, "Los datos violan una restricción de la base de datos."),
                _ => (StatusCodes.Status500InternalServerError, "Error al guardar en la base de datos.")
            },
            _ => (StatusCodes.Status500InternalServerError, "Error interno del servidor.")
        };

        context.Result = new ObjectResult(new { detail }) { StatusCode = status };
        context.ExceptionHandled = true;
    }
}
