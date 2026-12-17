namespace SalaryCalculator.SalaryApi;

/// <summary>
/// Percentages and limits that define the salary structure.
/// Bound from the "SalaryRules" section of appsettings.json, so a rule change needs no code change.
/// </summary>
public sealed class SalaryRules
{
    public const string SectionName = "SalaryRules";

    /// <summary>Basic is the monthly total divided by this number (2.25 makes Basic 4/9 of the total).</summary>
    public decimal TotalToBasicDivisor { get; init; }

    /// <summary>House rent allowance as a percentage of Basic.</summary>
    public decimal HraPercentOfBasic { get; init; }

    /// <summary>Conveyance allowance as a percentage of Basic.</summary>
    public decimal ConveyancePercentOfBasic { get; init; }

    /// <summary>Education allowance, a fixed amount per month.</summary>
    public decimal EducationAllowancePerMonth { get; init; }

    /// <summary>Provident fund percentage. Employer and employee each pay it on the same PF wage.</summary>
    public decimal PfPercent { get; init; }

    /// <summary>Lowest annual fixed CTC the structure supports. Below it Other Allowance would go negative.</summary>
    public decimal MinimumFixedCtc { get; init; }

    /// <summary>Highest annual fixed CTC accepted.</summary>
    public decimal MaximumFixedCtc { get; init; }

    public bool IsValid() =>
        TotalToBasicDivisor > 1
        && HraPercentOfBasic >= 0
        && ConveyancePercentOfBasic >= 0
        && EducationAllowancePerMonth >= 0
        && PfPercent is >= 0 and < 100
        && MinimumFixedCtc > 0
        && MaximumFixedCtc > MinimumFixedCtc;
}
