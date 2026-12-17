namespace SalaryCalculator.TaxApi.Services;

/// <summary>Works out the surcharge on high incomes.</summary>
public interface ISurchargeCalculator
{
    /// <summary>Surcharge on the tax after the rebate, with marginal relief at each income threshold.</summary>
    decimal Calculate(decimal taxableIncome, decimal taxAfterRebate);
}
