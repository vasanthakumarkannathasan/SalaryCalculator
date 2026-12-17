using SalaryCalculator.Contracts;
using SalaryCalculator.GatewayApi.Clients;
using SalaryCalculator.SalaryApi.Services;
using SalaryCalculator.TaxApi.Services;

namespace SalaryCalculator.Tests;

/// <summary>A salary client that returns a ready-made response.</summary>
internal sealed class FakeSalaryClient(SalaryStructureResponse response) : ISalaryClient
{
    public Task<SalaryStructureResponse> GetStructureAsync(decimal fixedCtc, CancellationToken cancellationToken) =>
        Task.FromResult(response);
}

/// <summary>A tax client that returns a ready-made response and remembers what it was asked.</summary>
internal sealed class FakeTaxClient(TaxResponse response) : ITaxClient
{
    public decimal? ReceivedAnnualGross { get; private set; }

    public Task<TaxResponse> CalculateAsync(decimal annualGrossSalary, CancellationToken cancellationToken)
    {
        ReceivedAnnualGross = annualGrossSalary;
        return Task.FromResult(response);
    }
}

/// <summary>A salary client that calls the real calculator in the same process, without HTTP.</summary>
internal sealed class InProcessSalaryClient(ISalaryStructureCalculator calculator) : ISalaryClient
{
    public Task<SalaryStructureResponse> GetStructureAsync(decimal fixedCtc, CancellationToken cancellationToken) =>
        Task.FromResult(calculator.Calculate(fixedCtc));
}

/// <summary>A tax client that calls the real calculator in the same process, without HTTP.</summary>
internal sealed class InProcessTaxClient(ITaxCalculator calculator) : ITaxClient
{
    public Task<TaxResponse> CalculateAsync(decimal annualGrossSalary, CancellationToken cancellationToken) =>
        Task.FromResult(calculator.Calculate(annualGrossSalary));
}
