using System.Net;

namespace SalaryCalculator.GatewayApi.Clients;

internal static class DownstreamResponseExtensions
{
    /// <summary>Turns a 400 into a <see cref="DownstreamValidationException"/>; any other failure throws <see cref="HttpRequestException"/>.</summary>
    public static async Task ThrowIfFailedAsync(this HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(cancellationToken);
            throw new DownstreamValidationException(problem?.Errors ?? new Dictionary<string, string[]>());
        }

        response.EnsureSuccessStatusCode();
    }
}
