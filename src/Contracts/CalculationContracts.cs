namespace SalaryCalculator.Contracts;

/// <summary>What the web page sends: the fixed annual CTC.</summary>
public sealed record CalculateRequest
{
    /// <summary>Annual fixed CTC in rupees. Variable pay is not part of it.</summary>
    public required decimal FixedCtc { get; init; }
}

/// <summary>Monthly earnings that make up the gross pay.</summary>
/// <param name="Basic">Basic salary.</param>
/// <param name="HouseRentAllowance">House rent allowance.</param>
/// <param name="ConveyanceAllowance">Conveyance allowance.</param>
/// <param name="EducationAllowance">Education allowance.</param>
/// <param name="OtherAllowance">Other allowance.</param>
/// <param name="GrossPay">Sum of the five components.</param>
public sealed record EarningsBreakdown(
    decimal Basic,
    decimal HouseRentAllowance,
    decimal ConveyanceAllowance,
    decimal EducationAllowance,
    decimal OtherAllowance,
    decimal GrossPay);

/// <summary>Monthly deductions taken out of the fixed CTC.</summary>
/// <param name="EmployerPf">Provident fund paid by the employer.</param>
/// <param name="EmployeePf">Provident fund paid by the employee.</param>
/// <param name="TotalPf">Employer plus employee provident fund.</param>
/// <param name="IncomeTax">Monthly income tax (TDS) under the new regime.</param>
/// <param name="TotalDeductions">Total provident fund plus income tax.</param>
public sealed record DeductionsBreakdown(
    decimal EmployerPf,
    decimal EmployeePf,
    decimal TotalPf,
    decimal IncomeTax,
    decimal TotalDeductions);

/// <summary>Everything the web page shows for one fixed CTC.</summary>
/// <param name="FixedCtcAnnual">Annual fixed CTC that was supplied.</param>
/// <param name="FixedCtcMonthly">Fixed CTC divided by 12.</param>
/// <param name="Earnings">Monthly salary components.</param>
/// <param name="Deductions">Monthly deductions.</param>
/// <param name="TakeHomeMonthly">Gross pay minus employee PF minus income tax, per month.</param>
/// <param name="TakeHomeAnnual">Monthly take-home times 12.</param>
/// <param name="TaxDetails">Working of the annual income tax.</param>
public sealed record CalculationResult(
    decimal FixedCtcAnnual,
    decimal FixedCtcMonthly,
    EarningsBreakdown Earnings,
    DeductionsBreakdown Deductions,
    decimal TakeHomeMonthly,
    decimal TakeHomeAnnual,
    TaxResponse TaxDetails);
