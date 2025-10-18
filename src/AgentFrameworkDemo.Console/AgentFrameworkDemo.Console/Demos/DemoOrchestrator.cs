using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AgentFrameworkDemo.Console.Demos;

public class DemoOrchestrator
{
    private readonly IEnumerable<IDemo> _demos;
    private readonly ILogger<DemoOrchestrator> _logger;

    public DemoOrchestrator(IEnumerable<IDemo> demos, ILogger<DemoOrchestrator> logger)
    {
        _demos = demos;
        _logger = logger;
    }

    public async Task RunAsync(string? name, string[]? args = null, CancellationToken ct = default)
    {
        name ??= "demo1";
        var demo = _demos.FirstOrDefault(d => string.Equals(d.Name, name, StringComparison.OrdinalIgnoreCase));
        if (demo is null)
        {
            var list = string.Join(", ", _demos.Select(d => d.Name));
            _logger.LogError("Unknown demo '{Name}'. Available: {List}", name, list);
            return;
        }
        await demo.RunAsync(args, ct);
    }
}
