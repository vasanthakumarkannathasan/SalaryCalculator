using Microsoft.Extensions.Options;
using SalaryCalculator.Contracts;

namespace SalaryCalculator.SalaryApi.Services;

public sealed class ProvidentFundCalculator(IOptions<SalaryRules> options) : IProvidentFundCalculator
{
    public decimal Calculate(decimal monthlyTotal, decimal houseRentAllowance, decimal conveyanceAllowance)
    {
        var rate = options.Value.PfPercent / 100m;

        // Total = HRA + Conveyance + PF wage + PF, and PF = rate x PF wage.
        // So PF wage = (Total - HRA - Conveyance) / (1 + rate) and PF = rate x PF wage.
        var pf = rate * (monthlyTotal - houseRentAllowance - conveyanceAllowance) / (1 + rate);
        return Money.Round(pf);
    }
}
