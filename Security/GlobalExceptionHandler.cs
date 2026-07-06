using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Oracle.ManagedDataAccess.Client;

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
    // 1. Logueamos el error. 
    // Como tu repositorio usa LogContext, Serilog automáticamente pegará 
    // las etiquetas "Repositorio" y "RFC_Operador" a este log de aquí.
    _logger.LogError(exception, "Ocurrió una excepción controlada por el GlobalExceptionHandler.");

    // 2. Evaluamos el tipo de excepción usando "Pattern Matching" (Coincidencia de patrones)
    var (statusCode, title, detail) = exception switch
    {
      // Si tú lanzaste un throw new KeyNotFoundException("El operador no existe");
      KeyNotFoundException => (
          StatusCodes.Status404NotFound,
          "Recurso no encontrado",
          exception.Message
      ),

      // Si la base de datos falló y dejó subir una OracleException
      OracleException oracleEx => (
          StatusCodes.Status500InternalServerError,
          "Error en el servicio de datos",
          // Nota: En producción, podrías ocultar el detail real por seguridad
          $"La base de datos rechazó la operación. Código: {oracleEx.Number}"
      ),

      // Si alguien lanza un throw new ArgumentException(...)
      ArgumentException => (
          StatusCodes.Status400BadRequest,
          "Argumentos inválidos",
          exception.Message
      ),

      // El caso por defecto ("Atrapalotodo") para cualquier otro error (ej. NullReferenceException)
      _ => (
          StatusCodes.Status500InternalServerError,
          "Error interno del servidor",
          "Se ha producido un error inesperado al procesar su solicitud."
      )
    };

    // 3. Empaquetamos la respuesta en el formato estándar RFC 9457 (ProblemDetails)
    var problemDetails = new ProblemDetails
    {
      Status = statusCode,
      Title = title,
      Detail = detail,
      Instance = httpContext.Request.Path // Incluye la ruta (ej: /api/operadores/1)
    };

    // 4. Se lo devolvemos al cliente
    httpContext.Response.StatusCode = statusCode;
    await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

    // 5. Retornar 'true' significa: "Yo me encargo de esta excepción, corta el circuito aquí".
    return true;
  }
}