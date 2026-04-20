using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Sigecur.Api.Application.Common.DTOs;
using Sigecur.Api.Domain.Exceptions;

namespace Sigecur.Api.Presentation.Filters;

// ============================================================
// Filtro global de excepciones.
// Centraliza el manejo de todos los errores en un único lugar:
//   - DomainException → usa su propio StatusCode y ErrorCode
//   - Cualquier otra Exception → 500 genérico (sin exponer detalles)
// ============================================================

public sealed class GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var (statusCode, errorResponse) = Build(context.Exception, context.HttpContext);

        if (statusCode >= 500)
            logger.LogError(context.Exception, "[{Method}] {Path} → {Status}",
                context.HttpContext.Request.Method, context.HttpContext.Request.Path, statusCode);
        else
            logger.LogWarning("[{Method}] {Path} → {Status}: {Message}",
                context.HttpContext.Request.Method, context.HttpContext.Request.Path,
                statusCode, errorResponse.Message);

        context.Result = new ObjectResult(errorResponse) { StatusCode = statusCode };
        context.ExceptionHandled = true;
    }

    private static (int statusCode, ApiErrorResponse response) Build(Exception ex, HttpContext ctx)
    {
        var timestamp = DateTime.UtcNow.ToString("O");
        var path = ctx.Request.Path.Value ?? string.Empty;

        if (ex is DomainException domain)
        {
            return (domain.StatusCode, new ApiErrorResponse
            {
                Message = domain.Message,
                ErrorCode = domain.ErrorCode,
                Timestamp = timestamp,
                Path = path
            });
        }

        return (500, new ApiErrorResponse
        {
            Message = "An unexpected error occurred",
            ErrorCode = "INTERNAL_SERVER_ERROR",
            Timestamp = timestamp,
            Path = path
        });
    }
}
