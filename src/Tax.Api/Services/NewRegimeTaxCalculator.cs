using Microsoft.Extensions.Options;
using SalaryCalculator.Contracts;

namespace SalaryCalculator.TaxApi.Services;

public sealed class NewRegimeTaxCalculator(
    IOptions<TaxRules> options,
    ISlabTaxCalculator slabTaxCalculator,
    IRebateCalculator rebateCalculator,
    ISurchargeCalculator surchargeCalculator) : ITaxCalculator
{
    private const decimal MonthsPerYear = 12m;

    public TaxResponse Calculate(decimal annualGrossSalary)
    {
        var rules = options.Value;

        var taxableIncome = Math.Max(0m, annualGrossSalary - rules.StandardDeduction);
        var slabs = slabTaxCalculator.Calculate(taxableIncome);
        var slabTax = slabs.Sum(line => line.Tax);

        var rebate = rebateCalculator.Calculate(taxableIncome, slabTax);
        var taxAfterRebate = slabTax - rebate;
        var surcharge = surchargeCalculator.Calculate(taxableIncome, taxAfterRebate);

        var taxBeforeCess = taxAfterRebate + surcharge;
        var cess = Money.Round(taxBeforeCess * rules.CessPercent / 100m);
        var annualTax = taxBeforeCess + cess;
        var monthlyTax = Money.Round(annualTax / MonthsPerYear);

        return new TaxResponse(
            annualGrossSalary,
            rules.StandardDeduction,
            taxableIncome,
            slabs,
            slabTax,
            rebate,
            surcharge,
            cess,
            annualTax,
            monthlyTax);
    }
}
