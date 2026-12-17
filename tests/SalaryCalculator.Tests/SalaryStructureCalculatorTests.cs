using Microsoft.Extensions.Options;
using SalaryCalculator.SalaryApi.Services;

namespace SalaryCalculator.Tests;

public class SalaryStructureCalculatorTests
{
    private static SalaryStructureCalculator CreateCalculator()
    {
        var options = Options.Create(Rules.Salary);
        return new SalaryStructureCalculator(options, new ProvidentFundCalculator(options));
    }

    // fixed CTC, monthly total, basic, HRA, conveyance, other, gross pay, PF
    [Theory]
    [InlineData(600000, 50000, 22222, 13333, 2222, 2532, 46309, 3691)]
    [InlineData(1500000, 125000, 55556, 33334, 5556, 15328, 115774, 9226)]
    [InlineData(3000000, 250000, 111111, 66667, 11111, 36659, 231548, 18452)]
    [InlineData(6000000, 500000, 222222, 133333, 22222, 79318, 463095, 36905)]
    [InlineData(2200000, 183333, 81481, 48889, 8148, 25283, 169801, 13532)]
    [InlineData(1800000, 150000, 66667, 40000, 6667, 19595, 138929, 11071)]
    public void Splits_the_fixed_ctc_into_the_expected_components(
        int fixedCtc, int monthlyTotal, int basic, int hra, int conveyance, int other, int grossPay, int pf)
    {
        var result = CreateCalculator().Calculate(fixedCtc);

        Assert.Equal(monthlyTotal, result.MonthlyTotal);
        Assert.Equal(basic, result.Basic);
        Assert.Equal(hra, result.HouseRentAllowance);
        Assert.Equal(conveyance, result.ConveyanceAllowance);
        Assert.Equal(6000m, result.EducationAllowance);
        Assert.Equal(other, result.OtherAllowance);
        Assert.Equal(grossPay, result.GrossPay);
        Assert.Equal(pf, result.EmployerPf);
        Assert.Equal(pf, result.EmployeePf);
    }

    [Fact]
    public void Pf_is_twelve_percent_of_basic_plus_education_plus_other()
    {
        var result = CreateCalculator().Calculate(2200000);

        var pfWage = result.Basic + result.EducationAllowance + result.OtherAllowance;

        Assert.Equal(Math.Round(pfWage * 0.12m, MidpointRounding.AwayFromZero), result.EmployerPf);
    }

    [Fact]
    public void Parts_add_up_to_the_monthly_total_and_other_allowance_is_never_negative_from_the_minimum_upwards()
    {
        var calculator = CreateCalculator();

        for (var fixedCtc = (int)Rules.Salary.MinimumFixedCtc; fixedCtc <= 1_200_000; fixedCtc++)
        {
            var result = calculator.Calculate(fixedCtc);

            Assert.True(result.OtherAllowance >= 0, $"Other Allowance is negative for a fixed CTC of {fixedCtc}.");
            Assert.Equal(result.MonthlyTotal, result.GrossPay + result.EmployerPf);
        }
    }

    [Fact]
    public void Parts_add_up_to_the_monthly_total_for_larger_salaries()
    {
        var calculator = CreateCalculator();

        for (var fixedCtc = 1_200_000; fixedCtc <= 100_000_000; fixedCtc += 9_973)
        {
            var result = calculator.Calculate(fixedCtc);

            Assert.True(result.OtherAllowance >= 0);
            Assert.Equal(result.MonthlyTotal, result.GrossPay + result.EmployerPf);
        }
    }
}
