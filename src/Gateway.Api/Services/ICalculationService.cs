using SalaryCalculator.Contracts;

namespace SalaryCalculator.GatewayApi.Services;

/// <summary>Turns a fixed CTC into the full result the page shows.</summary>
public interface ICalculationService
{
    Task<CalculationResult> CalculateAsync(decimal fixedCtc, CancellationToken cancellationToken);
}
