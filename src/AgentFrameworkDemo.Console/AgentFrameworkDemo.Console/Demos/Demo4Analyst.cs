using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using AgentFrameworkDemo.Console.Agents;

namespace AgentFrameworkDemo.Console.Demos;

public class Demo4Analyst : IDemo
{
    private readonly ILogger<Demo4Analyst> _logger;
    private readonly IServiceProvider _sp;
    public string Name => "analyst";

    public Demo4Analyst(ILogger<Demo4Analyst> logger, IServiceProvider sp)
    { _logger = logger; _sp = sp; }

    public async Task RunAsync(string[]? args = null, CancellationToken ct = default)
    {
        _logger.LogInformation("=== Demo 4: Analyst Agent (Foundry + SerpAPI) ===");
        var analyst = _sp.GetRequiredService<AnalystAgent>();
        var input = args?.Length > 0 ? string.Join(' ', args) : "Assess the current state and opportunities in green hydrogen in 2025";
        var result = await analyst.ActAsync(input, context: string.Empty);
        _logger.LogInformation("Analyst Result:\n{Result}", result);
        _logger.LogInformation("Demo 4 completed!");
    }
}
