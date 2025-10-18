using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using AgentFrameworkDemo.Console.Agents;

namespace AgentFrameworkDemo.Console.Demos;

public class DemoHybrid : IDemo
{
    private readonly ILogger<DemoHybrid> _logger;
    private readonly IServiceProvider _sp;
    public string Name => "hybrid";

    public DemoHybrid(ILogger<DemoHybrid> logger, IServiceProvider sp)
    { _logger = logger; _sp = sp; }

    public async Task RunAsync(string[]? args = null, CancellationToken ct = default)
    {
        _logger.LogInformation("=== Demo: Hybrid Workflow (Analyst + Research + Market + Writer + Review) ===");
        var hybrid = _sp.GetRequiredService<HybridWorkflow>();
        var topic = args?.Length > 0 ? args[0] : "AI in Retail";
        var region = args?.Length > 1 ? string.Join(' ', args.Skip(1)) : "Europe";
        var result = await hybrid.RunAsync(topic, region, ct);
        _logger.LogInformation("Hybrid Result:\n{Result}", result);
        _logger.LogInformation("Hybrid demo completed!");
    }
}
