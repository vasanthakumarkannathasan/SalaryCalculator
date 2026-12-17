namespace SalaryCalculator.SalaryApi.Services;

/// <summary>Works out the provident fund for one month.</summary>
public interface IProvidentFundCalculator
{
    /// <summary>
    /// Employer PF (equal to the employee PF) from the monthly total and the two allowances that sit outside the PF wage.
    /// </summary>
    decimal Calculate(decimal monthlyTotal, decimal houseRentAllowance, decimal conveyanceAllowance);
}
