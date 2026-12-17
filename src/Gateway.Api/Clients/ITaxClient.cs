using SalaryCalculator.Contracts;

namespace SalaryCalculator.GatewayApi.Clients;

/// <summary>Calls the tax service.</summary>
public interface ITaxClient
{
    Task<TaxResponse> CalculateAsync(decimal annualGrossSalary, CancellationToken cancellationToken);
}
