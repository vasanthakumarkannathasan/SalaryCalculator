using Microsoft.Extensions.Options;
using SalaryCalculator.Contracts;

namespace SalaryCalculator.TaxApi.Services;

public sealed class SlabTaxCalculator(IOptions<TaxRules> options) : ISlabTaxCalculator
{
    public IReadOnlyList<TaxSlabLine> Calculate(decimal taxableIncome)
    {
        var lines = new List<TaxSlabLine>();
        decimal lower = 0;

        foreach (var slab in options.Value.Slabs)
        {
            var upper = slab.UpTo ?? decimal.MaxValue;
            var amountInSlab = Math.Min(taxableIncome, upper) - lower;

            if (amountInSlab > 0)
            {
                var tax = Money.Round(amountInSlab * slab.RatePercent / 100m);
                lines.Add(new TaxSlabLine(lower, slab.UpTo, slab.RatePercent, amountInSlab, tax));
            }

            if (taxableIncome <= upper)
            {
                break;
            }

            lower = upper;
        }

        return lines;
    }

    public decimal TotalTax(decimal taxableIncome) => Calculate(taxableIncome).Sum(line => line.Tax);
}
