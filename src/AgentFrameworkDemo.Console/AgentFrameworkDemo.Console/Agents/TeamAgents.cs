namespace AgentFrameworkDemo.Console.Agents;

using AgentFrameworkDemo.Console.Tools;
using AgentFrameworkDemo.Console.Services.Memory;
using Microsoft.Extensions.Configuration;

// Simple in-process multi-agent orchestration for demo purposes only
public abstract class BaseAgent
{
    public string Role { get; }
    public string Instructions { get; }
    protected BaseAgent(string role, string instructions)
    {
        Role = role; Instructions = instructions;
    }
    public abstract Task<string> ActAsync(string input, string context);
}

public class ResearchAgent : BaseAgent
{
    private SearchTool? _search; // Google CSE
    private SerpSearchTool? _serp; // SerpAPI
    private readonly IMemoryStore? _memory;
    private readonly string _threadId;

    public ResearchAgent(IMemoryStore? memory = null, string? threadId = null) : base("Researcher", "Gather comprehensive information")
    {
        _memory = memory; _threadId = threadId ?? Guid.NewGuid().ToString("n");
    }

    public void SetSearchTool(SearchTool tool) => _search = tool;
    public void SetSerpTool(SerpSearchTool tool) => _serp = tool;

    public override async Task<string> ActAsync(string input, string context)
    {
        if (_memory != null) await _memory.AddMessageAsync(_threadId, "system", $"Research input: {input}");

        // Prefer SerpAPI; fallback to Google CSE; otherwise static summary
        string research;
        if (_serp != null)
        {
            var results = await _serp.SearchAsync(input);
            research = $"[Research] {results}";
        }
        else if (_search != null)
        {
            var query = $"site:.gov OR site:.edu {input}";
            var results = await _search.SearchAsync(query);
            research = $"[Research] {results}";
        }
        else
        {
            research = $"[Research] Key points for {input}: market growth, trends, challenges, latest breakthroughs.";
        }

        if (_memory != null) await _memory.AddMessageAsync(_threadId, "assistant", research);
        return research;
    }
}

public class WriterAgent : BaseAgent
{
    private readonly IMemoryStore? _memory; private readonly string _threadId;
    public WriterAgent(IMemoryStore? memory = null, string? threadId = null) : base("Writer", "Transform research into engaging content")
    { _memory = memory; _threadId = threadId ?? Guid.NewGuid().ToString("n"); }
    public override async Task<string> ActAsync(string input, string context)
    {
        var content = $"[Draft] Based on research: {context}. Here is a concise, reader-friendly article with sections and bullets.";
        if (_memory != null) await _memory.AddMessageAsync(_threadId, "assistant", content);
        return content;
    }
}

public class ReviewAgent : BaseAgent
{
    private readonly IMemoryStore? _memory; private readonly string _threadId;
    public ReviewAgent(IMemoryStore? memory = null, string? threadId = null) : base("Reviewer", "Quality check")
    { _memory = memory; _threadId = threadId ?? Guid.NewGuid().ToString("n"); }
    public override async Task<string> ActAsync(string input, string context)
    {
        var review = $"[Review] Checked clarity, accuracy, structure. Approved with minor suggestions. Final content: {context}";
        if (_memory != null)
        {
            await _memory.AddMessageAsync(_threadId, "assistant", review);
            await _memory.AddNoteAsync("final", context);
        }
        return review;
    }
}

public class AnalystAgent : BaseAgent
{
    private readonly FoundryChatClient _foundry;
    private readonly IConfiguration _config;
    private readonly SerpSearchTool _serp;
    private readonly IMemoryStore? _memory; private readonly string _threadId;

    public AnalystAgent(FoundryChatClient foundry, IConfiguration config, SerpSearchTool serp, IMemoryStore? memory = null, string? threadId = null)
        : base("Analyst", "Analyze, plan, research using web, and provide iterative feedback with reasoning")
    {
        _foundry = foundry; _config = config; _serp = serp; _memory = memory; _threadId = threadId ?? Guid.NewGuid().ToString("n");
    }

    public override async Task<string> ActAsync(string input, string context)
    {
        if (_memory != null) await _memory.AddMessageAsync(_threadId, "user", input);

        var f = _config.GetSection("AzureAIFoundry");
        var endpoint = f["ProjectEndpoint"]; var deployment = f["ModelDeploymentName"]; var apiKey = f["ApiKey"];
        if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(deployment) || string.IsNullOrWhiteSpace(apiKey))
        {
            var serpOnly = await _serp.SearchAsync(input);
            var out0 = $"[Analyst] (Foundry not configured) Web findings:\n{serpOnly}";
            if (_memory != null) await _memory.AddMessageAsync(_threadId, "assistant", out0);
            return out0;
        }

        // Step 1: Plan
        var plan = await _foundry.CompleteAsync(new Uri(endpoint!), deployment!, apiKey!,
            systemPrompt: "You are an analyst that decomposes tasks into steps. Respond with a step-by-step plan.",
            userPrompt: $"Task: {input}. Provide 3-5 steps plan.");
        if (_memory != null) await _memory.AddNoteAsync("plan", plan);

        // Step 2: Research via SerpAPI
        var research = await _serp.SearchAsync(input);
        if (_memory != null) await _memory.AddNoteAsync("research", research.Length > 500 ? research[..500] + "..." : research);

        // Step 3: Synthesize and feedback
        var feedback = await _foundry.CompleteAsync(new Uri(endpoint!), deployment!, apiKey!,
            systemPrompt: "You are an analyst that summarizes findings and outlines next actions concisely.",
            userPrompt: $"Task: {input}. Plan: {plan}\nFindings:\n{research}\nProvide insights and next best actions.");
        if (_memory != null) await _memory.AddNoteAsync("feedback", feedback);

        var output = $"[Analyst]\nPlan:\n{plan}\n\nFindings:\n{research}\n\nFeedback:\n{feedback}";
        if (_memory != null) await _memory.AddMessageAsync(_threadId, "assistant", output);
        return output;
    }
}

public class AgentTeam
{
    private readonly string _name;
    private readonly List<BaseAgent> _agents = new();
    public AgentTeam(string name) { _name = name; }

    public AgentTeam WithAgent(BaseAgent agent) { _agents.Add(agent); return this; }

    public async Task<string> RunAsync(string task)
    {
        string state = string.Empty;
        foreach (var agent in _agents)
        {
            state = await agent.ActAsync(task, state);
        }
        return state;
    }
}
