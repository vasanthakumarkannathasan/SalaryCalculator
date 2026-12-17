namespace SalaryCalculator.GatewayApi.Clients;

/// <summary>Thrown when a downstream service rejects the input with a 400 response.</summary>
public sealed class DownstreamValidationException(IDictionary<string, string[]> errors)
    : Exception("A calculation service rejected the input.")
{
    /// <summary>The validation messages from the service, keyed by field name.</summary>
    public IDictionary<string, string[]> Errors { get; } = errors;
}
