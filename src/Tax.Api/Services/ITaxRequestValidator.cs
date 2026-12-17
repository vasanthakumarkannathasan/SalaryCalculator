using SalaryCalculator.Contracts;

namespace SalaryCalculator.TaxApi.Services;

/// <summary>Checks a tax request against the configured limits.</summary>
public interface ITaxRequestValidator
{
    /// <returns>Error messages keyed by field name, or an empty dictionary when the request is valid.</returns>
    IDictionary<string, string[]> Validate(TaxRequest request);
}
