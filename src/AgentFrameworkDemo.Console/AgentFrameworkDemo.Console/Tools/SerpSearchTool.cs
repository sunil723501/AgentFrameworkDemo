using System.ComponentModel;
using AgentFrameworkDemo.Console.Services;
using Microsoft.Extensions.Configuration;

namespace AgentFrameworkDemo.Console.Tools;

public class SerpSearchTool
{
    private readonly SerpApiClient _client;
    private readonly IConfiguration _config;

    public SerpSearchTool(SerpApiClient client, IConfiguration config)
    {
        _client = client;
        _config = config;
    }

    [Description("Search the internet using SerpAPI (requires SerpAPI:ApiKey in config)")]
    public async Task<string> SearchAsync(string query)
    {
        var apiKey = _config["SerpAPI:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return "SerpAPI ApiKey missing in configuration.";
        }
        try
        {
            var results = await _client.SearchAsync(apiKey!, query, count: 5);
            return string.Join("\n\n", results.Select(r => $"- {r.Title}\n{r.Link}\n{r.Snippet}"));
        }
        catch (HttpRequestException ex)
        {
            return $"SerpAPI request failed: {(int?)ex.StatusCode ?? 0} {ex.Message}";
        }
    }
}
