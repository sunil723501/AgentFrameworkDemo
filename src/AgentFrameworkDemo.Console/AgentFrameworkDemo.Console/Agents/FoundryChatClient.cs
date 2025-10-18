using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AgentFrameworkDemo.Console.Agents;

public class FoundryChatClient
{
    private readonly HttpClient _http;
    private readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web);

    public FoundryChatClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<string> CompleteAsync(Uri projectEndpoint, string deploymentName, string apiKey, string systemPrompt, string userPrompt, CancellationToken ct = default)
    {
        // Build Azure OpenAI Chat Completions endpoint
        // https://{projectEndpoint}/openai/deployments/{deployment}/chat/completions?api-version=2024-06-01
        var builder = new UriBuilder(projectEndpoint);
        var path = builder.Path.TrimEnd('/') + $"/openai/deployments/{deploymentName}/chat/completions";
        builder.Path = path;
        var endpoint = new Uri(builder.Uri, "?api-version=2024-06-01");

        using var req = new HttpRequestMessage(HttpMethod.Post, endpoint);
        req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        req.Headers.Add("api-key", apiKey);

        var payload = new ChatCompletionsRequest
        {
            Messages =
            [
                new ChatMessage { Role = "system", Content = systemPrompt },
                new ChatMessage { Role = "user", Content = userPrompt }
            ],
            MaxTokens = 400,
            Temperature = 0.2f
        };

        var json = JsonSerializer.Serialize(payload, _json);
        req.Content = new StringContent(json, Encoding.UTF8, "application/json");

        using var res = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
        res.EnsureSuccessStatusCode();

        await using var stream = await res.Content.ReadAsStreamAsync(ct);
        var body = await JsonSerializer.DeserializeAsync<ChatCompletionsResponse>(stream, _json, ct);
        var content = body?.Choices?.FirstOrDefault()?.Message?.Content
                      ?? body?.Choices?.FirstOrDefault()?.Delta?.Content
                      ?? string.Empty;
        return content;
    }

    private sealed class ChatCompletionsRequest
    {
        [JsonPropertyName("messages")] public List<ChatMessage> Messages { get; set; } = new();
        [JsonPropertyName("max_tokens")] public int? MaxTokens { get; set; }
        [JsonPropertyName("temperature")] public float? Temperature { get; set; }
    }

    private sealed class ChatCompletionsResponse
    {
        [JsonPropertyName("choices")] public List<Choice> Choices { get; set; } = new();
    }

    private sealed class Choice
    {
        [JsonPropertyName("message")] public ChatMessage? Message { get; set; }
        // Some responses may use streaming delta shapes; keep for robustness
        [JsonPropertyName("delta")] public ChatMessage? Delta { get; set; }
    }

    private sealed class ChatMessage
    {
        [JsonPropertyName("role")] public string Role { get; set; } = string.Empty;
        [JsonPropertyName("content")] public string Content { get; set; } = string.Empty;
    }
}
