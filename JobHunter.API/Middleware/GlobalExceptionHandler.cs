
using JobHunter.Application.Exceptions;
using JobHunter.Infrastructure.Providers.Jooble;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace JobHunter.API.Middleware;

public sealed class GlobalExceptionHandler
    : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IWebHostEnvironment _environment;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IWebHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, message) = exception switch
        {
            ApiQuotaExceededException =>
                (429, "Daily API quota exhausted."),

            ArgumentException =>
                (400, "Invalid request parameters."),

            KeyNotFoundException =>
                (404, "Requested resource was not found."),

            JoobleApiException =>
                (502, "Jooble API request failed."),

            _ =>
                (500, "An unexpected server error occurred.")
        };

        if (_environment.IsDevelopment())
        {
            _logger.LogError(
                exception,
                "Request failed: {Path}",
                httpContext.Request.Path);
        }

        httpContext.Response.StatusCode = statusCode;

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = message,

            Detail = _environment.IsDevelopment()
                ? exception.Message
                : null
        };

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            cancellationToken);

        return true;
    }
}
