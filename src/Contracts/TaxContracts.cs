namespace SalaryCalculator.Contracts;

/// <summary>Input for the new-regime income tax calculation.</summary>
public sealed record TaxRequest
{
    /// <summary>Gross pay for the whole year in rupees, before the standard deduction.</summary>
    public required decimal AnnualGrossSalary { get; init; }
}

/// <summary>Tax charged on the part of the taxable income that falls in one slab.</summary>
/// <param name="From">Lower limit of the slab.</param>
/// <param name="To">Upper limit of the slab, or null for the top slab.</param>
/// <param name="RatePercent">Tax rate of the slab in percent.</param>
/// <param name="TaxableAmount">Part of the taxable income that falls in this slab.</param>
/// <param name="Tax">Tax on that part.</param>
public sealed record TaxSlabLine(decimal From, decimal? To, decimal RatePercent, decimal TaxableAmount, decimal Tax);

/// <summary>Full working of the annual income tax under the new regime.</summary>
/// <param name="AnnualGrossSalary">Gross pay for the year.</param>
/// <param name="StandardDeduction">Standard deduction subtracted from the gross pay.</param>
/// <param name="TaxableIncome">Gross pay minus the standard deduction.</param>
/// <param name="Slabs">Tax for each slab the taxable income reaches.</param>
/// <param name="SlabTax">Sum of the slab taxes.</param>
/// <param name="Rebate">Section 87A rebate (or marginal relief) taken off the slab tax.</param>
/// <param name="Surcharge">Surcharge after marginal relief; zero below 50 lakh.</param>
/// <param name="Cess">Health and education cess.</param>
/// <param name="AnnualTax">Total income tax for the year.</param>
/// <param name="MonthlyTax">Annual tax divided by 12.</param>
public sealed record TaxResponse(
    decimal AnnualGrossSalary,
    decimal StandardDeduction,
    decimal TaxableIncome,
    IReadOnlyList<TaxSlabLine> Slabs,
    decimal SlabTax,
    decimal Rebate,
    decimal Surcharge,
    decimal Cess,
    decimal AnnualTax,
    decimal MonthlyTax);
