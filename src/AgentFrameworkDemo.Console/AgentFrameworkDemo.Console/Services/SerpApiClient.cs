using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AgentFrameworkDemo.Console.Services;

public class SerpApiClient
{
    private readonly HttpClient _http;
    private readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web);

    public SerpApiClient(HttpClient http)
    {
        _http = http;
        _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        _http.BaseAddress ??= new Uri("https://serpapi.com/");
    }

    public async Task<IReadOnlyList<SearchResult>> SearchAsync(string apiKey, string query, int count = 5, CancellationToken ct = default)
    {
        var url = $"search.json?engine=google&q={Uri.EscapeDataString(query)}&num={count}&api_key={Uri.EscapeDataString(apiKey)}";
        using var res = await _http.GetAsync(url, ct);
        if (!res.IsSuccessStatusCode)
        {
            var body = await res.Content.ReadAsStringAsync(ct);
            throw new HttpRequestException($"SerpAPI error {(int)res.StatusCode} {res.ReasonPhrase}: {body}", null, res.StatusCode);
        }

        await using var stream = await res.Content.ReadAsStreamAsync(ct);
        var bodyObj = await JsonSerializer.DeserializeAsync<SerpApiResponse>(stream, _json, ct);
        var results = bodyObj?.OrganicResults?.Select(i => new SearchResult(i.Title ?? string.Empty, i.Link ?? string.Empty, i.Snippet ?? string.Empty)).ToList()
                      ?? new List<SearchResult>();
        return results;
    }

    public record SearchResult(string Title, string Link, string Snippet);

    private sealed class SerpApiResponse
    {
        [JsonPropertyName("organic_results")] public List<Item>? OrganicResults { get; set; }
    }
    private sealed class Item
    {
        [JsonPropertyName("title")] public string? Title { get; set; }
        [JsonPropertyName("link")] public string? Link { get; set; }
        [JsonPropertyName("snippet")] public string? Snippet { get; set; }
    }
}
