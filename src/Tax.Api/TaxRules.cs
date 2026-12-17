namespace SalaryCalculator.TaxApi;

/// <summary>
/// New-regime income tax rules for one financial year.
/// Bound from the "TaxRules" section of appsettings.json, so a budget change is a settings edit, not a code change.
/// </summary>
public sealed class TaxRules
{
    public const string SectionName = "TaxRules";

    /// <summary>Standard deduction for salaried employees, per year.</summary>
    public decimal StandardDeduction { get; init; }

    /// <summary>Section 87A: no tax up to this taxable income.</summary>
    public decimal RebateIncomeLimit { get; init; }

    /// <summary>Section 87A: largest rebate that can be given.</summary>
    public decimal RebateMaximum { get; init; }

    /// <summary>Health and education cess, in percent of tax plus surcharge.</summary>
    public decimal CessPercent { get; init; }

    /// <summary>Highest annual gross salary accepted.</summary>
    public decimal MaximumAnnualGrossSalary { get; init; }

    /// <summary>Income slabs in ascending order. The last slab has no upper limit.</summary>
    public List<TaxSlabRule> Slabs { get; init; } = [];

    /// <summary>Surcharge bands in ascending order of the income they start above.</summary>
    public List<SurchargeRule> Surcharges { get; init; } = [];

    public bool IsValid()
    {
        if (StandardDeduction < 0 || RebateIncomeLimit < 0 || RebateMaximum < 0 || MaximumAnnualGrossSalary <= 0)
        {
            return false;
        }

        if (CessPercent is < 0 or > 100 || Slabs.Count == 0 || Slabs[^1].UpTo is not null)
        {
            return false;
        }

        decimal previousLimit = 0;
        for (var i = 0; i < Slabs.Count; i++)
        {
            var slab = Slabs[i];
            if (slab.RatePercent is < 0 or > 100)
            {
                return false;
            }

            if (i < Slabs.Count - 1)
            {
                if (slab.UpTo is not { } upTo || upTo <= previousLimit)
                {
                    return false;
                }

                previousLimit = upTo;
            }
        }

        decimal previousThreshold = 0;
        foreach (var surcharge in Surcharges)
        {
            if (surcharge.IncomeAbove <= previousThreshold || surcharge.RatePercent is < 0 or > 100)
            {
                return false;
            }

            previousThreshold = surcharge.IncomeAbove;
        }

        return true;
    }
}

/// <summary>One income slab: income up to <see cref="UpTo"/> is taxed at <see cref="RatePercent"/>.</summary>
public sealed class TaxSlabRule
{
    /// <summary>Upper limit of the slab, or null for the top slab.</summary>
    public decimal? UpTo { get; init; }

    public decimal RatePercent { get; init; }
}

/// <summary>Surcharge that applies once taxable income goes above <see cref="IncomeAbove"/>.</summary>
public sealed class SurchargeRule
{
    public decimal IncomeAbove { get; init; }

    public decimal RatePercent { get; init; }
}
