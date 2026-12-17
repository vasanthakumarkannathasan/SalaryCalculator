using SalaryCalculator.Contracts;

namespace SalaryCalculator.TaxApi.Services;

/// <summary>Applies the income slabs to a taxable income.</summary>
public interface ISlabTaxCalculator
{
    /// <summary>Tax for each slab that the taxable income reaches into.</summary>
    IReadOnlyList<TaxSlabLine> Calculate(decimal taxableIncome);

    /// <summary>Total slab tax on an income, before rebate, surcharge and cess.</summary>
    decimal TotalTax(decimal taxableIncome);
}
