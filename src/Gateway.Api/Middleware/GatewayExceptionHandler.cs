using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace SalaryCalculator.GatewayApi.Middleware;

/// <summary>Turns "a service cannot be reached" failures into a 503 Problem Details response.</summary>
internal sealed class GatewayExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GatewayExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not (HttpRequestException or TaskCanceledException) || httpContext.RequestAborted.IsCancellationRequested)
        {
            return false;
        }

        logger.LogWarning("A calculation service could not be reached: {Reason}", exception.Message);

        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status503ServiceUnavailable,
            Title = "Service unavailable",
            Detail = "The calculation services are not reachable right now. Please try again in a moment."
        };

        httpContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem
        });
    }
}
