// Correct sample. Demonstrates:
// - typed HttpClient injected via IHttpClientFactory
// - primary constructor
// - CancellationToken propagation
// - System.Text.Json (ReadFromJsonAsync) instead of Newtonsoft
// - IOptions for config
using Microsoft.Extensions.Options;
using System.Net.Http.Json;

public sealed class EnrichmentClient(HttpClient http, IOptions<EnrichmentOptions> opts) {
    public async Task<EnrichmentData?> GetAsync(int orderId, CancellationToken ct) {
        using var req = new HttpRequestMessage(HttpMethod.Get, $"/enrich/{orderId}");
        req.Headers.Authorization = new("Bearer", opts.Value.ApiKey);
        var res = await http.SendAsync(req, ct);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<EnrichmentData>(ct);
    }
}

public sealed record EnrichmentData(int OrderId, string Region, decimal Risk);
public sealed class EnrichmentOptions { public string ApiKey { get; init; } = ""; }
