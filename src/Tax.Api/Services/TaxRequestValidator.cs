using System.Globalization;
using Microsoft.Extensions.Options;
using SalaryCalculator.Contracts;

namespace SalaryCalculator.TaxApi.Services;

public sealed class TaxRequestValidator(IOptions<TaxRules> options) : ITaxRequestValidator
{
    private static readonly CultureInfo Indian = CultureInfo.GetCultureInfo("en-IN");

    public IDictionary<string, string[]> Validate(TaxRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (request.AnnualGrossSalary < 0)
        {
            errors["annualGrossSalary"] = ["Annual gross salary cannot be negative."];
        }
        else if (request.AnnualGrossSalary > options.Value.MaximumAnnualGrossSalary)
        {
            var limit = options.Value.MaximumAnnualGrossSalary.ToString("C0", Indian);
            errors["annualGrossSalary"] = [$"Annual gross salary must not be more than {limit}."];
        }

        return errors;
    }
}
