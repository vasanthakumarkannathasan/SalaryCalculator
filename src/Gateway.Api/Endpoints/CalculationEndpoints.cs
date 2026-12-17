using Microsoft.AspNetCore.Http.HttpResults;
using SalaryCalculator.Contracts;
using SalaryCalculator.GatewayApi.Clients;
using SalaryCalculator.GatewayApi.Services;

namespace SalaryCalculator.GatewayApi.Endpoints;

public static class CalculationEndpoints
{
    public static IEndpointRouteBuilder MapCalculationEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/calculate", Calculate)
            .WithName("CalculateTakeHome")
            .WithSummary("Fixed CTC to monthly take-home")
            .WithDescription("Splits the fixed CTC into salary components, works out the provident fund and the new-regime income tax, and returns the monthly take-home.");

        return app;
    }

    private static async Task<Results<Ok<CalculationResult>, ValidationProblem>> Calculate(
        CalculateRequest request,
        ICalculationService service,
        CancellationToken cancellationToken)
    {
        if (request.FixedCtc <= 0)
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["fixedCtc"] = ["Enter your annual fixed CTC."]
            });
        }

        try
        {
            return TypedResults.Ok(await service.CalculateAsync(request.FixedCtc, cancellationToken));
        }
        catch (DownstreamValidationException rejection)
        {
            // Expected input mistakes (such as a CTC that is too low) are not server errors, so they skip the exception middleware.
            return TypedResults.ValidationProblem(rejection.Errors);
        }
    }
}
