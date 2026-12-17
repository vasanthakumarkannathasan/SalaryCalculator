using SalaryCalculator.Contracts;

namespace SalaryCalculator.SalaryApi.Services;

/// <summary>Splits a fixed annual CTC into the monthly salary structure.</summary>
public interface ISalaryStructureCalculator
{
    SalaryStructureResponse Calculate(decimal fixedCtc);
}
