using Microsoft.Extensions.Options;

namespace SalaryCalculator.TaxApi.Services;

public sealed class RebateCalculator(IOptions<TaxRules> options) : IRebateCalculator
{
    public decimal Calculate(decimal taxableIncome, decimal slabTax)
    {
        var rules = options.Value;

        if (taxableIncome <= rules.RebateIncomeLimit)
        {
            return Math.Min(slabTax, rules.RebateMaximum);
        }

        var incomeAboveLimit = taxableIncome - rules.RebateIncomeLimit;
        return slabTax > incomeAboveLimit ? slabTax - incomeAboveLimit : 0m;
    }
}
