using Microsoft.Extensions.Options;
using SalaryCalculator.Contracts;
using SalaryCalculator.SalaryApi.Services;

namespace SalaryCalculator.Tests;

public class SalaryRequestValidatorTests
{
    private static SalaryRequestValidator CreateValidator() => new(Options.Create(Rules.Salary));

    [Theory]
    [InlineData(425000)]
    [InlineData(2200000)]
    [InlineData(1000000000)]
    public void Accepts_amounts_within_the_limits(int fixedCtc)
    {
        var errors = CreateValidator().Validate(new SalaryStructureRequest { FixedCtc = fixedCtc });

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(424999)]
    public void Rejects_amounts_below_the_minimum_with_an_indian_formatted_message(int fixedCtc)
    {
        var errors = CreateValidator().Validate(new SalaryStructureRequest { FixedCtc = fixedCtc });

        var message = Assert.Single(errors["fixedCtc"]);
        Assert.Contains("4,25,000", message);
    }

    [Fact]
    public void Rejects_amounts_above_the_maximum()
    {
        var errors = CreateValidator().Validate(new SalaryStructureRequest { FixedCtc = 1000000001m });

        Assert.Single(errors["fixedCtc"]);
    }
}
