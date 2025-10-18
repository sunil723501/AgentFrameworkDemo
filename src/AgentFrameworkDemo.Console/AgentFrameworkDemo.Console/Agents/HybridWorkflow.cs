using AgentFrameworkDemo.Console.Services.Memory;
using AgentFrameworkDemo.Console.Tools;
using Microsoft.Extensions.Logging;

namespace AgentFrameworkDemo.Console.Agents;

public class HybridWorkflow
{
    private readonly AnalystAgent _analyst;
    private readonly ResearchAgent _research;
    private readonly WriterAgent _writer;
    private readonly ReviewAgent _review;
    private readonly MarketResearchWorkflow _market;
    private readonly SearchTool _search;
    private readonly IMemoryStore _memory;
    private readonly ILogger<HybridWorkflow> _logger;
    private readonly string _threadId = Guid.NewGuid().ToString("n");

    public HybridWorkflow(
        AnalystAgent analyst,
        ResearchAgent research,
        WriterAgent writer,
        ReviewAgent review,
        MarketResearchWorkflow market,
        SearchTool search,
        IMemoryStore memory,
        ILogger<HybridWorkflow> logger)
    {
        _analyst = analyst;
        _research = research;
        _writer = writer;
        _review = review;
        _market = market;
        _search = search;
        _memory = memory;
        _logger = logger;
    }

    public async Task<string> RunAsync(string topic, string? region = null, CancellationToken ct = default)
    {
        var scope = string.IsNullOrWhiteSpace(region) ? topic : $"{topic} in {region}";
        await _memory.AddMessageAsync(_threadId, "user", $"Hybrid workflow request: {scope}");

        // 1) Analyst plans and provides initial insights (Foundry + SerpAPI inside AnalystAgent)
        var analystOut = await _analyst.ActAsync($"Create a plan and summarize key insights for: {scope}", context: string.Empty);
        await _memory.AddNoteAsync("hybrid-plan", analystOut);

        // 2) ResearchAgent gathers additional sources (Google CSE via SearchTool)
        _research.SetSearchTool(_search);
        var researchOut = await _research.ActAsync(scope, context: string.Empty);
        await _memory.AddNoteAsync("hybrid-research", researchOut);

        // 3) MarketResearchWorkflow compiles a structured report (Foundry + SerpAPI)
        var marketReport = await _market.RunAsync(topic, region, ct);
        var marketReportShort = marketReport.Length > 3000 ? marketReport[..3000] + "..." : marketReport;
        await _memory.AddNoteAsync("hybrid-report", marketReportShort);

        // 4) WriterAgent crafts an executive summary using all context
        var writerInput = $"Executive summary for {scope}";
        var writerContext = $"ANALYST:\n{analystOut}\n\nRESEARCH:\n{researchOut}\n\nREPORT (excerpt):\n{marketReportShort}";
        var draft = await _writer.ActAsync(writerInput, writerContext);
        await _memory.AddNoteAsync("hybrid-draft", draft);

        // 5) ReviewAgent quality check
        var review = await _review.ActAsync($"Review executive summary for {scope}", draft);
        await _memory.AddNoteAsync("hybrid-review", review);

        // Compose final
        var final = $@" Hybrid Report: {scope} 

-- Analyst Plan & Insights --
{analystOut}

-- Research Summary --
{researchOut}

-- Executive Summary (Draft) --
{draft}

-- Review --
{review}

(Full Market Report stored in memory notes: topic 'market-report' and 'hybrid-report')";

        await _memory.AddMessageAsync(_threadId, "assistant", final);
        _logger.LogInformation("Hybrid workflow completed for {Scope}", scope);
        return final;
    }
}
