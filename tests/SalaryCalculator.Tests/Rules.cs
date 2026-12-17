using Microsoft.Extensions.Configuration;
using SalaryCalculator.SalaryApi;
using SalaryCalculator.TaxApi;

namespace SalaryCalculator.Tests;

/// <summary>Loads the real rule files that Salary.Api and Tax.Api ship with, so the tests check the actual settings.</summary>
internal static class Rules
{
    public static SalaryRules Salary { get; } = Load<SalaryRules>("salary.appsettings.json", SalaryRules.SectionName);

    public static TaxRules Tax { get; } = Load<TaxRules>("tax.appsettings.json", TaxRules.SectionName);

    private static T Load<T>(string fileName, string section) where T : class
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "rules", fileName), optional: false)
            .Build();

        return configuration.GetSection(section).Get<T>()
            ?? throw new InvalidOperationException($"The {section} section is missing from {fileName}.");
    }
}
