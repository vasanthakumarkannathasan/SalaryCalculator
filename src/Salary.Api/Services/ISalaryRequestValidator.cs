using SalaryCalculator.Contracts;

namespace SalaryCalculator.SalaryApi.Services;

/// <summary>Checks a salary request against the configured limits.</summary>
public interface ISalaryRequestValidator
{
    /// <returns>Error messages keyed by field name, or an empty dictionary when the request is valid.</returns>
    IDictionary<string, string[]> Validate(SalaryStructureRequest request);
}
