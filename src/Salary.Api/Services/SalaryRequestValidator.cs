using System.Globalization;
using Microsoft.Extensions.Options;
using SalaryCalculator.Contracts;

namespace SalaryCalculator.SalaryApi.Services;

public sealed class SalaryRequestValidator(IOptions<SalaryRules> options) : ISalaryRequestValidator
{
    private static readonly CultureInfo Indian = CultureInfo.GetCultureInfo("en-IN");

    public IDictionary<string, string[]> Validate(SalaryStructureRequest request)
    {
        var rules = options.Value;
        var errors = new Dictionary<string, string[]>();

        if (request.FixedCtc < rules.MinimumFixedCtc)
        {
            errors["fixedCtc"] = [$"Fixed CTC must be at least {Rupees(rules.MinimumFixedCtc)} a year for this salary structure."];
        }
        else if (request.FixedCtc > rules.MaximumFixedCtc)
        {
            errors["fixedCtc"] = [$"Fixed CTC must not be more than {Rupees(rules.MaximumFixedCtc)} a year."];
        }

        return errors;
    }

    private static string Rupees(decimal amount) => amount.ToString("C0", Indian);
}
