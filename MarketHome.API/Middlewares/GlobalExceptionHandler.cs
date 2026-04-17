using MarketHome.Contracts.DTOs.Response;
using MarketHome.Core.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace MarketHome.API.Middlewares
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "Error no controlado: {Message}", exception.Message);

            // Determinamos el Status Code según el tipo de excepción
            var (statusCode, title) = exception switch
            {
                // Excepción de negocio definida en .Core
                PersistenceException => (HttpStatusCode.BadRequest, "Error de persistencia"),
                EntityNotFoundException => (HttpStatusCode.NotFound, "Entidad no encontrada"),
                KeyNotFoundException => (HttpStatusCode.NotFound, "Recurso no encontrado"),
                UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "No autorizado"),
                _ => (HttpStatusCode.InternalServerError, "Error interno del servidor")
            };

            var problemDetails = new ProblemDetails
            {
                Status = (int)statusCode,
                Title = title,
                Detail = exception.Message,
                Instance = $"{httpContext.Request.Method} {httpContext.Request.Path}",
                Extensions =
                {
                    ["errors"] = new[]
                    {
                        new ErrorDto
                        {
                            Code = exception.Message.GetHashCode().ToString(), // Código de error basado en el mensaje,
                            Description = exception.Message
                        }
                    }
                }
            };

            httpContext.Response.StatusCode = problemDetails.Status.Value;

            await httpContext.Response
                .WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
