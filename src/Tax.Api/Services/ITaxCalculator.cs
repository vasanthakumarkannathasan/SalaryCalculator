using SalaryCalculator.Contracts;

namespace SalaryCalculator.TaxApi.Services;

/// <summary>Calculates the annual and monthly income tax for a gross salary.</summary>
public interface ITaxCalculator
{
    TaxResponse Calculate(decimal annualGrossSalary);
}
