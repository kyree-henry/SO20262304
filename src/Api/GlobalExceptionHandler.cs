using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SO20262304.Domain.Exceptions;

namespace SO20262304.Application.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
  private readonly ILogger<GlobalExceptionHandler> _logger;

  public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    => _logger = logger;

  public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
  {
    _logger.LogError(exception, "An unhandled exception has occurred.");

    ProblemDetails problemDetails = exception switch
    {
      BadRequestException badRequest => new ProblemDetails
      {
        Title = "BadRequest",
        Detail = badRequest.Message,
        Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
        Status = StatusCodes.Status400BadRequest,
        Extensions = new Dictionary<string, object?>
        {
          { "errors", badRequest.Errors }
        }
      },
      ValidationException validationException => new ProblemDetails
      {
        Title = "Validation Error",
        Detail = "One or more validation failures have occurred.",
        Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
        Status = StatusCodes.Status400BadRequest,
        Extensions = new Dictionary<string, object?>
        {
          { "errors", validationException.Errors.GroupBy(e => e.PropertyName, e => e.ErrorMessage)
                        .ToDictionary(failureGroup => failureGroup.Key, failureGroup => failureGroup.ToArray()) }
        }
      },
      NotFoundException notFound => new ProblemDetails
      {
        Title = "NotFound",
        Detail = notFound.Message,
        Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
        Status = StatusCodes.Status404NotFound,
        Extensions = new Dictionary<string, object?>
        {
          { "errors", notFound.Errors }
        }
      },
      _ => new ProblemDetails
      {
        Title = "Server error",
        Type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
        Status = StatusCodes.Status500InternalServerError,
        Detail = exception.Message
      }
    };

    httpContext.Response.StatusCode = problemDetails.Status!.Value;
    httpContext.Response.ContentType = "application/json";
    
    string json = JsonConvert.SerializeObject(problemDetails);
    await httpContext.Response.WriteAsync(json, cancellationToken);

    return true;
  }
}
