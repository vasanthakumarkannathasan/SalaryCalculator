using Microsoft.AspNetCore.Http.HttpResults;
using SalaryCalculator.Contracts;
using SalaryCalculator.TaxApi.Services;

namespace SalaryCalculator.TaxApi.Endpoints;

public static class TaxEndpoints
{
    public static IEndpointRouteBuilder MapTaxEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/tax", CalculateTax)
            .WithName("CalculateNewRegimeTax")
            .WithSummary("Work out the new-regime income tax for an annual gross salary")
            .WithDescription("Applies the standard deduction, the slabs, the section 87A rebate, any surcharge and the cess. Returns the slab-by-slab working and the monthly tax.");

        return app;
    }

    private static Results<Ok<TaxResponse>, ValidationProblem> CalculateTax(
        TaxRequest request,
        ITaxRequestValidator validator,
        ITaxCalculator calculator)
    {
        var errors = validator.Validate(request);
        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors);
        }

        return TypedResults.Ok(calculator.Calculate(request.AnnualGrossSalary));
    }
}
