namespace SalaryCalculator.TaxApi.Services;

/// <summary>Works out the section 87A rebate.</summary>
public interface IRebateCalculator
{
    /// <summary>
    /// Amount taken off the slab tax by the rebate. Just above the income limit this is marginal relief,
    /// so the tax never rises faster than the income above the limit.
    /// </summary>
    decimal Calculate(decimal taxableIncome, decimal slabTax);
}
