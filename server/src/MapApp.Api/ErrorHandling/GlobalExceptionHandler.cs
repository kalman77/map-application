using MapApp.Application.Exceptions;
using MapApp.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MapApp.Api.ErrorHandling;

/// <summary>
/// Turns exceptions into RFC 7807 problem responses:
/// validation errors become 400, anything unexpected becomes 500 without internal details.
/// </summary>
public sealed partial class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        ProblemDetails problem = exception switch
        {
            RequestValidationException ex => new ValidationProblemDetails(
                ex.Errors.ToDictionary(e => e.Key, e => e.Value))
            {
                Title = "The request is invalid.",
                Status = StatusCodes.Status400BadRequest,
            },
            DomainValidationException ex => new ProblemDetails
            {
                Title = "The request is invalid.",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest,
            },
            _ => new ProblemDetails
            {
                Title = "An unexpected error occurred.",
                Status = StatusCodes.Status500InternalServerError,
            },
        };

        if (problem.Status == StatusCodes.Status500InternalServerError)
        {
            LogUnhandled(logger, exception);
        }

        httpContext.Response.StatusCode = problem.Status!.Value;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception,
        });
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Unhandled exception")]
    private static partial void LogUnhandled(ILogger logger, Exception exception);
}
