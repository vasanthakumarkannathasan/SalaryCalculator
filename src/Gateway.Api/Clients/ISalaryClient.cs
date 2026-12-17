using SalaryCalculator.Contracts;

namespace SalaryCalculator.GatewayApi.Clients;

/// <summary>Calls the salary service.</summary>
public interface ISalaryClient
{
    Task<SalaryStructureResponse> GetStructureAsync(decimal fixedCtc, CancellationToken cancellationToken);
}
