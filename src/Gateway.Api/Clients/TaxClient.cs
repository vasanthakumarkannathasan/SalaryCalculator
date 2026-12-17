using SalaryCalculator.Contracts;

namespace SalaryCalculator.GatewayApi.Clients;

public sealed class TaxClient(HttpClient httpClient) : ITaxClient
{
    public async Task<TaxResponse> CalculateAsync(decimal annualGrossSalary, CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "/api/tax",
            new TaxRequest { AnnualGrossSalary = annualGrossSalary },
            cancellationToken);

        await response.ThrowIfFailedAsync(cancellationToken);

        return await response.Content.ReadFromJsonAsync<TaxResponse>(cancellationToken)
            ?? throw new InvalidOperationException("The tax service returned an empty response.");
    }
}
