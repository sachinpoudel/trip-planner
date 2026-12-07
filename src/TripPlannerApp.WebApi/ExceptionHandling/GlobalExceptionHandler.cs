using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace TripPlannerApp.WebApi.ExceptionHandling;

public sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger,
    IHostEnvironment environment) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
        {
            logger.LogDebug(
                "Request was cancelled by the client. TraceId: {TraceId}",
                httpContext.TraceIdentifier);
            return true;
        }

        var (statusCode, title, detail) = MapException(exception);

        httpContext.Response.StatusCode = statusCode;

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(
                exception,
                "Unhandled exception mapped to {StatusCode}. TraceId: {TraceId}",
                statusCode,
                httpContext.TraceIdentifier);
        }
        else
        {
            logger.LogWarning(
                "Handled {ExceptionType} mapped to {StatusCode}. TraceId: {TraceId}",
                exception.GetType().Name,
                statusCode,
                httpContext.TraceIdentifier);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

        var written = await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problemDetails
        });

        if (!written)
        {
            httpContext.Response.ContentType = "application/problem+json";
            await httpContext.Response.WriteAsync(
                JsonSerializer.Serialize(problemDetails, JsonSerializerOptions.Web),
                cancellationToken);
        }

        return true;
    }

    private (int StatusCode, string Title, string Detail) MapException(Exception exception)
    {
        return exception switch
        {
            ArgumentException argumentException =>
                (StatusCodes.Status400BadRequest, "Bad Request", argumentException.Message),

            OperationCanceledException =>
                (StatusCodes.Status504GatewayTimeout, "Gateway Timeout",
                    "The upstream service did not respond in time."),

            HttpRequestException =>
                (StatusCodes.Status502BadGateway, "Bad Gateway",
                    "An upstream service failed to process the request."),

            JsonException =>
                (StatusCodes.Status502BadGateway, "Bad Gateway",
                    "An upstream service returned an invalid response."),

            // Existing OSRM and Open-Meteo failures are represented as
            // InvalidOperationException, so they intentionally return 500 (not 502).
            InvalidOperationException =>
                (StatusCodes.Status500InternalServerError, "Internal Server Error",
                    environment.IsDevelopment()
                        ? exception.Message
                        : "An unexpected error occurred while processing the request."),

            _ =>
                (StatusCodes.Status500InternalServerError, "Internal Server Error",
                    environment.IsDevelopment()
                        ? exception.Message
                        : "An unexpected error occurred while processing the request.")
        };
    }
}
