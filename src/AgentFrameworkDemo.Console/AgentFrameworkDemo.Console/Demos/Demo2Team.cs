using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using AgentFrameworkDemo.Console.Agents;
using AgentFrameworkDemo.Console.Tools;

namespace AgentFrameworkDemo.Console.Demos;

public class Demo2Team : IDemo
{
    private readonly ILogger<Demo2Team> _logger;
    private readonly IServiceProvider _sp;
    public string Name => "demo2";

    public Demo2Team(ILogger<Demo2Team> logger, IServiceProvider sp)
    { _logger = logger; _sp = sp; }

    public async Task RunAsync(string[]? args = null, CancellationToken ct = default)
    {
        _logger.LogInformation("=== Demo 2: Multi-Agent Orchestration ===");
        var serp = _sp.GetRequiredService<SerpSearchTool>();
        var search = _sp.GetRequiredService<SearchTool>();
        var research = _sp.GetRequiredService<ResearchAgent>();
        research.SetSerpTool(serp);
        research.SetSearchTool(search); // fallback only

        var team = new AgentTeam("ContentTeam")
            .WithAgent(research)
            .WithAgent(_sp.GetRequiredService<WriterAgent>())
            .WithAgent(_sp.GetRequiredService<ReviewAgent>());

        var topic = args?.Length > 0 ? string.Join(' ', args) : "renewable energy";
        _logger.LogInformation("Running team workflow for topic: {Topic}", topic);
        var result = await team.RunAsync($"Create an article about {topic}");

        _logger.LogInformation("Team Result:\n{Result}", result);
        _logger.LogInformation("Demo 2 completed!");
    }
}
