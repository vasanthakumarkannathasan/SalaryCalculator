namespace SalaryCalculator.Contracts;

/// <summary>Input for splitting a fixed annual CTC into salary components.</summary>
public sealed record SalaryStructureRequest
{
    /// <summary>Annual fixed CTC in rupees. Variable pay is not part of it.</summary>
    public required decimal FixedCtc { get; init; }
}

/// <summary>Monthly salary structure worked out from a fixed annual CTC. Every amount is in rupees per month.</summary>
/// <param name="FixedCtc">The annual fixed CTC that was supplied.</param>
/// <param name="MonthlyTotal">Fixed CTC divided by 12 (gross pay plus the employer's PF).</param>
/// <param name="Basic">Basic salary.</param>
/// <param name="HouseRentAllowance">House rent allowance.</param>
/// <param name="ConveyanceAllowance">Conveyance allowance.</param>
/// <param name="EducationAllowance">Education allowance.</param>
/// <param name="OtherAllowance">Balancing allowance that makes the parts add up to the monthly total.</param>
/// <param name="GrossPay">Basic, HRA, conveyance, education and other allowance added together (Part A).</param>
/// <param name="EmployerPf">Provident fund the employer pays on top of gross pay (Part B).</param>
/// <param name="EmployeePf">Provident fund deducted from the employee's gross pay.</param>
public sealed record SalaryStructureResponse(
    decimal FixedCtc,
    decimal MonthlyTotal,
    decimal Basic,
    decimal HouseRentAllowance,
    decimal ConveyanceAllowance,
    decimal EducationAllowance,
    decimal OtherAllowance,
    decimal GrossPay,
    decimal EmployerPf,
    decimal EmployeePf);
