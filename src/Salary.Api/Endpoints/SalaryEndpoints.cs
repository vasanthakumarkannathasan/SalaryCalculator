using Microsoft.AspNetCore.Http.HttpResults;
using SalaryCalculator.Contracts;
using SalaryCalculator.SalaryApi.Services;

namespace SalaryCalculator.SalaryApi.Endpoints;

public static class SalaryEndpoints
{
    public static IEndpointRouteBuilder MapSalaryEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/structure", CalculateStructure)
            .WithName("CalculateSalaryStructure")
            .WithSummary("Split a fixed annual CTC into salary components and provident fund")
            .WithDescription("Returns Basic, HRA, conveyance, education and other allowance, the gross pay and the employer and employee PF, all per month.");

        return app;
    }

    private static Results<Ok<SalaryStructureResponse>, ValidationProblem> CalculateStructure(
        SalaryStructureRequest request,
        ISalaryRequestValidator validator,
        ISalaryStructureCalculator calculator)
    {
        var errors = validator.Validate(request);
        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors);
        }

        return TypedResults.Ok(calculator.Calculate(request.FixedCtc));
    }
}
