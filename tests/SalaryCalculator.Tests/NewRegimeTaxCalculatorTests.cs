using Microsoft.Extensions.Options;
using SalaryCalculator.TaxApi.Services;

namespace SalaryCalculator.Tests;

public class NewRegimeTaxCalculatorTests
{
    private static NewRegimeTaxCalculator CreateCalculator()
    {
        var options = Options.Create(Rules.Tax);
        var slabs = new SlabTaxCalculator(options);
        return new NewRegimeTaxCalculator(options, slabs, new RebateCalculator(options), new SurchargeCalculator(options, slabs));
    }

    // annual gross, taxable income, slab tax, rebate, surcharge, cess, annual tax, monthly tax
    [Theory]
    [InlineData(2037612, 1962612, 192522, 0, 0, 7701, 200223, 16685)]      // fixed CTC 22,00,000
    [InlineData(1667148, 1592148, 118822, 0, 0, 4753, 123575, 10298)]      // fixed CTC 18,00,000
    [InlineData(555708, 480708, 4035, 4035, 0, 0, 0, 0)]                   // fixed CTC 6,00,000: the rebate makes it tax free
    [InlineData(1389288, 1314288, 77143, 0, 0, 3086, 80229, 6686)]         // fixed CTC 15,00,000
    [InlineData(2778576, 2703576, 391073, 0, 0, 15643, 406716, 33893)]     // fixed CTC 30,00,000
    [InlineData(5557140, 5482140, 1224642, 0, 122464, 53884, 1400990, 116749)] // fixed CTC 60,00,000: surcharge applies
    public void Works_out_the_expected_tax_for_the_worked_examples(
        int gross, int taxable, int slabTax, int rebate, int surcharge, int cess, int annualTax, int monthlyTax)
    {
        var result = CreateCalculator().Calculate(gross);

        Assert.Equal(75000m, result.StandardDeduction);
        Assert.Equal(taxable, result.TaxableIncome);
        Assert.Equal(slabTax, result.SlabTax);
        Assert.Equal(rebate, result.Rebate);
        Assert.Equal(surcharge, result.Surcharge);
        Assert.Equal(cess, result.Cess);
        Assert.Equal(annualTax, result.AnnualTax);
        Assert.Equal(monthlyTax, result.MonthlyTax);
    }

    [Fact]
    public void Lists_the_slabs_the_income_reaches_into()
    {
        var result = CreateCalculator().Calculate(2037612);

        Assert.Equal(5, result.Slabs.Count);
        Assert.Equal(new[] { 0m, 20000m, 40000m, 60000m, 72522m }, result.Slabs.Select(s => s.Tax));
        Assert.Equal(new[] { 0m, 5m, 10m, 15m, 20m }, result.Slabs.Select(s => s.RatePercent));
        Assert.Equal(1962612m, result.Slabs.Sum(s => s.TaxableAmount));
        Assert.Equal(1600000m, result.Slabs[^1].From);
        Assert.Equal(2000000m, result.Slabs[^1].To);
    }

    [Fact]
    public void The_top_slab_has_no_upper_limit()
    {
        var result = CreateCalculator().Calculate(2778576);

        Assert.Null(result.Slabs[^1].To);
        Assert.Equal(30m, result.Slabs[^1].RatePercent);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(75000)]
    [InlineData(400000)]
    [InlineData(1000000)]
    public void No_tax_for_small_incomes(int gross)
    {
        var result = CreateCalculator().Calculate(gross);

        Assert.Equal(0m, result.AnnualTax);
        Assert.Equal(0m, result.MonthlyTax);
    }

    [Fact]
    public void Gross_pay_of_12_75_lakh_is_tax_free_because_of_the_rebate()
    {
        var result = CreateCalculator().Calculate(1275000);

        Assert.Equal(1200000m, result.TaxableIncome);
        Assert.Equal(60000m, result.SlabTax);
        Assert.Equal(60000m, result.Rebate);
        Assert.Equal(0m, result.AnnualTax);
    }

    [Fact]
    public void Marginal_relief_limits_the_tax_to_the_income_above_the_rebate_limit()
    {
        // Taxable income 12,50,000: slab tax 67,500 but only 50,000 is above the 12,00,000 limit.
        var result = CreateCalculator().Calculate(1325000);

        Assert.Equal(67500m, result.SlabTax);
        Assert.Equal(17500m, result.Rebate);
        Assert.Equal(2000m, result.Cess);
        Assert.Equal(52000m, result.AnnualTax);
        Assert.Equal(4333m, result.MonthlyTax);
    }

    [Theory]
    // annual gross, slab tax, surcharge, annual tax
    [InlineData(5075000, 1080000, 0, 1123200)]       // taxable exactly 50,00,000: no surcharge yet
    [InlineData(5175000, 1110000, 70000, 1227200)]   // 51,00,000: surcharge capped by marginal relief
    [InlineData(10075000, 2580000, 258000, 2951520)] // 1,00,00,000: 10% surcharge
    [InlineData(10175000, 2610000, 328000, 3055520)] // 1,01,00,000: 15% surcharge capped by marginal relief
    public void Applies_surcharge_with_marginal_relief(int gross, int slabTax, int surcharge, int annualTax)
    {
        var result = CreateCalculator().Calculate(gross);

        Assert.Equal(slabTax, result.SlabTax);
        Assert.Equal(surcharge, result.Surcharge);
        Assert.Equal(annualTax, result.AnnualTax);
    }

    [Fact]
    public void Components_add_up_to_the_annual_tax()
    {
        var calculator = CreateCalculator();

        for (var gross = 0; gross <= 12_000_000; gross += 7_919)
        {
            var result = calculator.Calculate(gross);

            Assert.Equal(result.SlabTax - result.Rebate + result.Surcharge + result.Cess, result.AnnualTax);
            Assert.True(result.AnnualTax >= 0);
        }
    }
}
