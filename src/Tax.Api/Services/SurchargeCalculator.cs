using Microsoft.Extensions.Options;
using SalaryCalculator.Contracts;

namespace SalaryCalculator.TaxApi.Services;

public sealed class SurchargeCalculator(IOptions<TaxRules> options, ISlabTaxCalculator slabTaxCalculator) : ISurchargeCalculator
{
    public decimal Calculate(decimal taxableIncome, decimal taxAfterRebate)
    {
        var taxWithSurcharge = taxAfterRebate * (1 + RateAt(taxableIncome) / 100m);

        foreach (var threshold in options.Value.Surcharges.Select(s => s.IncomeAbove).Where(t => taxableIncome > t))
        {
            // Marginal relief: tax plus surcharge may not exceed the tax at the threshold
            // plus the income earned above the threshold.
            var taxAtThreshold = slabTaxCalculator.TotalTax(threshold);
            var cap = taxAtThreshold * (1 + RateAt(threshold) / 100m) + (taxableIncome - threshold);
            taxWithSurcharge = Math.Min(taxWithSurcharge, cap);
        }

        return Money.Round(taxWithSurcharge - taxAfterRebate);
    }

    // An income exactly on a threshold still belongs to the lower band.
    private decimal RateAt(decimal income) =>
        options.Value.Surcharges.Where(s => income > s.IncomeAbove).Select(s => s.RatePercent).LastOrDefault();
}
