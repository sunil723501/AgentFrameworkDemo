using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AgentFrameworkDemo.Console.Services;

public class GoogleCustomSearchClient
{
    private readonly HttpClient _http;
    private readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web);

    public GoogleCustomSearchClient(HttpClient http)
    {
        _http = http;
        _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        _http.BaseAddress ??= new Uri("https://www.googleapis.com/");
    }

    public async Task<IReadOnlyList<SearchResult>> SearchAsync(string apiKey, string cx, string query, int count = 5, CancellationToken ct = default)
    {
        var url = $"customsearch/v1?key={Uri.EscapeDataString(apiKey)}&cx={Uri.EscapeDataString(cx)}&q={Uri.EscapeDataString(query)}&num={count}";
        using var res = await _http.GetAsync(url, ct);
        if (!res.IsSuccessStatusCode)
        {
            var body = await res.Content.ReadAsStringAsync(ct);
            throw new HttpRequestException($"Google CSE error {(int)res.StatusCode} {res.ReasonPhrase}: {body}", null, res.StatusCode);
        }

        await using var stream = await res.Content.ReadAsStreamAsync(ct);
        var bodyObj = await JsonSerializer.DeserializeAsync<GoogleCseResponse>(stream, _json, ct);
        var results = bodyObj?.Items?.Select(i => new SearchResult(i.Title ?? string.Empty, i.Link ?? string.Empty, i.Snippet ?? string.Empty)).ToList()
                      ?? new List<SearchResult>();
        return results;
    }

    public record SearchResult(string Title, string Link, string Snippet);

    private sealed class GoogleCseResponse
    {
        [JsonPropertyName("items")] public List<Item>? Items { get; set; }
    }
    private sealed class Item
    {
        [JsonPropertyName("title")] public string? Title { get; set; }
        [JsonPropertyName("link")] public string? Link { get; set; }
        [JsonPropertyName("snippet")] public string? Snippet { get; set; }
    }
}
