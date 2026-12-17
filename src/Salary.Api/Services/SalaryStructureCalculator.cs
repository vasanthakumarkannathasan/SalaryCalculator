using Microsoft.Extensions.Options;
using SalaryCalculator.Contracts;

namespace SalaryCalculator.SalaryApi.Services;

public sealed class SalaryStructureCalculator(
    IOptions<SalaryRules> options,
    IProvidentFundCalculator providentFund) : ISalaryStructureCalculator
{
    private const decimal MonthsPerYear = 12m;

    public SalaryStructureResponse Calculate(decimal fixedCtc)
    {
        var rules = options.Value;

        var monthlyTotal = Money.Round(fixedCtc / MonthsPerYear);
        var basic = Money.Round(monthlyTotal / rules.TotalToBasicDivisor);
        var houseRent = Money.Round(basic * rules.HraPercentOfBasic / 100m);
        var conveyance = Money.Round(basic * rules.ConveyancePercentOfBasic / 100m);
        var education = rules.EducationAllowancePerMonth;
        var employerPf = providentFund.Calculate(monthlyTotal, houseRent, conveyance);

        // Other Allowance is the balancing figure, so the parts always add up to the monthly total.
        var other = monthlyTotal - basic - houseRent - conveyance - education - employerPf;
        if (other < 0)
        {
            throw new InvalidOperationException(
                $"Other Allowance came out negative for a fixed CTC of {fixedCtc}. Check MinimumFixedCtc in the SalaryRules settings.");
        }

        var grossPay = basic + houseRent + conveyance + education + other;

        return new SalaryStructureResponse(
            fixedCtc,
            monthlyTotal,
            basic,
            houseRent,
            conveyance,
            education,
            other,
            grossPay,
            employerPf,
            EmployeePf: employerPf);
    }
}
