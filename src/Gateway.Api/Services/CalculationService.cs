using SalaryCalculator.Contracts;
using SalaryCalculator.GatewayApi.Clients;

namespace SalaryCalculator.GatewayApi.Services;

public sealed class CalculationService(ISalaryClient salaryClient, ITaxClient taxClient) : ICalculationService
{
    private const int MonthsPerYear = 12;

    public async Task<CalculationResult> CalculateAsync(decimal fixedCtc, CancellationToken cancellationToken)
    {
        var salary = await salaryClient.GetStructureAsync(fixedCtc, cancellationToken);
        var tax = await taxClient.CalculateAsync(salary.GrossPay * MonthsPerYear, cancellationToken);

        var totalPf = salary.EmployerPf + salary.EmployeePf;
        var totalDeductions = totalPf + tax.MonthlyTax;
        var takeHomeMonthly = salary.GrossPay - salary.EmployeePf - tax.MonthlyTax;

        return new CalculationResult(
            FixedCtcAnnual: salary.FixedCtc,
            FixedCtcMonthly: salary.MonthlyTotal,
            Earnings: new EarningsBreakdown(
                salary.Basic,
                salary.HouseRentAllowance,
                salary.ConveyanceAllowance,
                salary.EducationAllowance,
                salary.OtherAllowance,
                salary.GrossPay),
            Deductions: new DeductionsBreakdown(
                salary.EmployerPf,
                salary.EmployeePf,
                totalPf,
                tax.MonthlyTax,
                totalDeductions),
            TakeHomeMonthly: takeHomeMonthly,
            TakeHomeAnnual: takeHomeMonthly * MonthsPerYear,
            TaxDetails: tax);
    }
}
