using System.ComponentModel;
using AgentFrameworkDemo.Console.Services;
using Microsoft.Extensions.Configuration;

namespace AgentFrameworkDemo.Console.Tools;

public class SearchTool
{
    private readonly GoogleCustomSearchClient _client;
    private readonly IConfiguration _config;

    public SearchTool(GoogleCustomSearchClient client, IConfiguration config)
    {
        _client = client;
        _config = config;
    }

    [Description("Search the internet using Google Custom Search (requires API key and CX in config)")]
    public async Task<string> SearchAsync(string query)
    {
        var apiKey = _config["GoogleCSE:ApiKey"];
        var cx = _config["GoogleCSE:Cx"];
        if (string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(cx))
        {
            return "GoogleCSE ApiKey/Cx missing in configuration.";
        }

        try
        {
            var results = await _client.SearchAsync(apiKey!, cx!, query, count: 5);
            return string.Join("\n\n", results.Select(r => $"- {r.Title}\n{r.Link}\n{r.Snippet}"));
        }
        catch (HttpRequestException ex)
        {
            return $"Google CSE request failed: {(int?)ex.StatusCode ?? 0} {ex.Message}";
        }
    }
}
