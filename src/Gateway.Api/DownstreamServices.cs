namespace SalaryCalculator.GatewayApi;

/// <summary>Where the gateway finds the two services it calls. Bound from the "Services" section of appsettings.json.</summary>
public sealed class DownstreamServices
{
    public const string SectionName = "Services";

    public string SalaryBaseUrl { get; init; } = string.Empty;

    public string TaxBaseUrl { get; init; } = string.Empty;

    /// <summary>How long to wait for one service call before giving up.</summary>
    public int TimeoutSeconds { get; init; } = 5;

    public bool IsValid() =>
        Uri.IsWellFormedUriString(SalaryBaseUrl, UriKind.Absolute)
        && Uri.IsWellFormedUriString(TaxBaseUrl, UriKind.Absolute)
        && TimeoutSeconds > 0;
}
