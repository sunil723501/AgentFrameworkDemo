using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using AgentFrameworkDemo.Console.Agents;

namespace AgentFrameworkDemo.Console.Demos;

public class Demo5Market : IDemo
{
    private readonly ILogger<Demo5Market> _logger;
    private readonly IServiceProvider _sp;
    public string Name => "market";

    public Demo5Market(ILogger<Demo5Market> logger, IServiceProvider sp)
    { _logger = logger; _sp = sp; }

    public async Task RunAsync(string[]? args = null, CancellationToken ct = default)
    {
        _logger.LogInformation("=== Demo 5: Market Research Workflow (Foundry + SerpAPI + Memory) ===");
        var workflow = _sp.GetRequiredService<MarketResearchWorkflow>();
        var topic = args?.Length > 0 ? args[0] : "AI in Healthcare";
        var region = args?.Length > 1 ? string.Join(' ', args.Skip(1)) : "North America";
        var report = await workflow.RunAsync(topic, region, ct);
        _logger.LogInformation("Market Research Report:\n{Report}", report);
        _logger.LogInformation("Demo 5 completed!");
    }
}
