namespace SalaryCalculator.Contracts;

/// <summary>The rounding rule used by every service: whole rupees, halves round up.</summary>
public static class Money
{
    public static decimal Round(decimal amount) => Math.Round(amount, 0, MidpointRounding.AwayFromZero);
}
