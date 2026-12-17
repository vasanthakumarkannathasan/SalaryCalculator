using SalaryCalculator.Contracts;

namespace SalaryCalculator.GatewayApi.Clients;

public sealed class SalaryClient(HttpClient httpClient) : ISalaryClient
{
    public async Task<SalaryStructureResponse> GetStructureAsync(decimal fixedCtc, CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "/api/structure",
            new SalaryStructureRequest { FixedCtc = fixedCtc },
            cancellationToken);

        await response.ThrowIfFailedAsync(cancellationToken);

        return await response.Content.ReadFromJsonAsync<SalaryStructureResponse>(cancellationToken)
            ?? throw new InvalidOperationException("The salary service returned an empty response.");
    }
}
