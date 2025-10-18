using System.Text;
using AgentFrameworkDemo.Console.Services.Memory;
using AgentFrameworkDemo.Console.Tools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AgentFrameworkDemo.Console.Agents;

public class MarketResearchWorkflow
{
    private readonly FoundryChatClient _foundry;
    private readonly SerpSearchTool _serp;
    private readonly IMemoryStore _memory;
    private readonly IConfiguration _config;
    private readonly ILogger<MarketResearchWorkflow> _logger;
    private readonly string _threadId = Guid.NewGuid().ToString("n");

    public MarketResearchWorkflow(
        FoundryChatClient foundry,
        SerpSearchTool serp,
        IMemoryStore memory,
        IConfiguration config,
        ILogger<MarketResearchWorkflow> logger)
    {
        _foundry = foundry;
        _serp = serp;
        _memory = memory;
        _config = config;
        _logger = logger;
    }

    public async Task<string> RunAsync(string topic, string? region = null, CancellationToken ct = default)
    {
        var scope = string.IsNullOrWhiteSpace(region) ? topic : $"{topic} in {region}";
        await _memory.AddMessageAsync(_threadId, "user", $"Market research request: {scope}");

        // 1) Gather sources (SerpAPI) for each section
        var queries = new Dictionary<string, string>
        {
            ["Executive Summary"] = $"overview and summary for {scope}",
            ["Market Size & Growth"] = $"market size CAGR and growth drivers for {scope}",
            ["Competitive Landscape"] = $"top competitors and market share for {scope}",
            ["Customer Segments"] = $"customer segments and use cases for {scope}",
            ["Trends & Risks"] = $"emerging trends and risks for {scope}",
            ["Regulations"] = $"key regulations and standards for {scope}",
            ["Recommendations"] = $"strategic recommendations for {scope}"
        };

        var contexts = new Dictionary<string, string>();
        foreach (var kvp in queries)
        {
            var results = await _serp.SearchAsync(kvp.Value);
            await _memory.AddNoteAsync($"sources:{kvp.Key}", results.Length > 1000 ? results[..1000] + "..." : results);
            contexts[kvp.Key] = results;
        }

        // 2) Generate sections with Foundry (GPT-4o) using contexts
        var f = _config.GetSection("AzureAIFoundry");
        var endpoint = f["ProjectEndpoint"]; var deployment = f["ModelDeploymentName"]; var apiKey = f["ApiKey"];
        var useFoundry = !string.IsNullOrWhiteSpace(endpoint) && !string.IsNullOrWhiteSpace(deployment) && !string.IsNullOrWhiteSpace(apiKey);

        async Task<string> GenerateSectionAsync(string title, string instructions, string contextBlock)
        {
            if (!useFoundry)
            {
                return $"{title}\n- Context not analyzed with LLM (missing Foundry config).\n{contextBlock}";
            }
            var sys = "You are an industry analyst producing concise, factual market research. Use bullet points, add 2-4 citations from provided links.";
            var user = $"Topic: {scope}. Section: {title}. Instructions: {instructions}.\n\nSources (use and cite when relevant):\n{contextBlock}";
            var content = await _foundry.CompleteAsync(new Uri(endpoint!), deployment!, apiKey!, sys, user, ct);
            await _memory.AddNoteAsync($"section:{title}", content);
            return content;
        }

        var report = new StringBuilder();
        report.AppendLine($"Market Research Report: {scope}");
        report.AppendLine(new string('=', 30));

        report.AppendLine(await GenerateSectionAsync("Executive Summary", "Provide a crisp summary with sizing, growth and key insights.", contexts["Executive Summary"]));
        report.AppendLine();
        report.AppendLine(await GenerateSectionAsync("Market Size & Growth", "Quantify size and CAGR, key drivers/inhibitors.", contexts["Market Size & Growth"]));
        report.AppendLine();
        report.AppendLine(await GenerateSectionAsync("Competitive Landscape", "List main competitors, positioning and differentiation.", contexts["Competitive Landscape"]));
        report.AppendLine();
        report.AppendLine(await GenerateSectionAsync("Customer Segments", "Identify primary segments and jobs-to-be-done.", contexts["Customer Segments"]));
        report.AppendLine();
        report.AppendLine(await GenerateSectionAsync("Trends & Risks", "Highlight emerging trends and risks with brief rationale.", contexts["Trends & Risks"]));
        report.AppendLine();
        report.AppendLine(await GenerateSectionAsync("Regulations", "Summarize key regulations/standards impacting adoption.", contexts["Regulations"]));
        report.AppendLine();
        report.AppendLine(await GenerateSectionAsync("Recommendations", "Provide 3-5 actionable recommendations.", contexts["Recommendations"]));

        var final = report.ToString();
        await _memory.AddNoteAsync("market-report", final);
        await _memory.AddMessageAsync(_threadId, "assistant", final);
        _logger.LogInformation("Market research completed for {Scope}", scope);
        return final;
    }
}
