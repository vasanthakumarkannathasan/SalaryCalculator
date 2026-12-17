using Microsoft.Extensions.Options;
using SalaryCalculator.Contracts;
using SalaryCalculator.GatewayApi.Services;
using SalaryCalculator.SalaryApi.Services;
using SalaryCalculator.TaxApi.Services;

namespace SalaryCalculator.Tests;

public class CalculationServiceTests
{
    [Fact]
    public async Task Take_home_is_gross_pay_minus_employee_pf_minus_monthly_tax()
    {
        var salary = new SalaryStructureResponse(2200000m, 183333m, 81481m, 48889m, 8148m, 6000m, 25283m, 169801m, 13532m, 13532m);
        var tax = new TaxResponse(2037612m, 75000m, 1962612m, [], 192522m, 0m, 0m, 7701m, 200223m, 16685m);
        var taxClient = new FakeTaxClient(tax);
        var service = new CalculationService(new FakeSalaryClient(salary), taxClient);

        var result = await service.CalculateAsync(2200000m, CancellationToken.None);

        Assert.Equal(139584m, result.TakeHomeMonthly);
        Assert.Equal(1675008m, result.TakeHomeAnnual);
        Assert.Equal(27064m, result.Deductions.TotalPf);
        Assert.Equal(43749m, result.Deductions.TotalDeductions);
        Assert.Equal(169801m, result.Earnings.GrossPay);
        Assert.Equal(result.FixedCtcMonthly - result.Deductions.TotalDeductions, result.TakeHomeMonthly);
        Assert.Same(tax, result.TaxDetails);
    }

    [Fact]
    public async Task Asks_the_tax_service_about_twelve_months_of_gross_pay()
    {
        var salary = new SalaryStructureResponse(2200000m, 183333m, 81481m, 48889m, 8148m, 6000m, 25283m, 169801m, 13532m, 13532m);
        var taxClient = new FakeTaxClient(new TaxResponse(0m, 0m, 0m, [], 0m, 0m, 0m, 0m, 0m, 0m));
        var service = new CalculationService(new FakeSalaryClient(salary), taxClient);

        await service.CalculateAsync(2200000m, CancellationToken.None);

        Assert.Equal(2037612m, taxClient.ReceivedAnnualGross);
    }

    // fixed CTC, monthly take-home
    [Theory]
    [InlineData(2200000, 139584)]
    [InlineData(1800000, 117560)]
    [InlineData(600000, 42618)]
    [InlineData(1500000, 99862)]
    [InlineData(3000000, 179203)]
    [InlineData(6000000, 309441)]
    public async Task Real_calculators_together_give_the_worked_take_home_figures(int fixedCtc, int expectedTakeHome)
    {
        var salaryOptions = Options.Create(Rules.Salary);
        var taxOptions = Options.Create(Rules.Tax);
        var slabs = new SlabTaxCalculator(taxOptions);
        var salaryCalculator = new SalaryStructureCalculator(salaryOptions, new ProvidentFundCalculator(salaryOptions));
        var taxCalculator = new NewRegimeTaxCalculator(taxOptions, slabs, new RebateCalculator(taxOptions), new SurchargeCalculator(taxOptions, slabs));
        var service = new CalculationService(new InProcessSalaryClient(salaryCalculator), new InProcessTaxClient(taxCalculator));

        var result = await service.CalculateAsync(fixedCtc, CancellationToken.None);

        Assert.Equal(expectedTakeHome, result.TakeHomeMonthly);
        Assert.Equal(result.FixedCtcMonthly - result.Deductions.TotalDeductions, result.TakeHomeMonthly);
    }
}
