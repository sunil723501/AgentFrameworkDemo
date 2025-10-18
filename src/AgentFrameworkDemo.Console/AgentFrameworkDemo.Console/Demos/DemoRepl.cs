using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using AgentFrameworkDemo.Console.Agents;
using AgentFrameworkDemo.Console.Services.Memory;
using AgentFrameworkDemo.Console.Tools;

namespace AgentFrameworkDemo.Console.Demos;

public class DemoRepl : IDemo
{
    private readonly ILogger<DemoRepl> _logger;
    private readonly IServiceProvider _sp;
    public string Name => "repl";

    public DemoRepl(ILogger<DemoRepl> logger, IServiceProvider sp)
    { _logger = logger; _sp = sp; }

    public async Task RunAsync(string[]? args = null, CancellationToken ct = default)
    {
        _logger.LogInformation("=== REPL: Type messages. Commands: /recall (last 5), /notes <topic>, /quit ===");

        var calculatorTool = _sp.GetRequiredService<CalculatorTool>();
        var weatherTool = _sp.GetRequiredService<WeatherTool>();
        var searchTool = _sp.GetRequiredService<SearchTool>();
        var memory = _sp.GetRequiredService<IMemoryStore>();

        var agent = new DemoAgent("Assistant", "You are a helpful assistant with calculation, search, and weather.", memory)
            .WithTool(calculatorTool)
            .WithTool(weatherTool)
            .WithTool(searchTool);

        while (true)
        {
            System.Console.Write(">> ");
            var line = System.Console.ReadLine();
            if (line is null) break;
            if (line.Equals("/quit", StringComparison.OrdinalIgnoreCase)) break;

            if (line.StartsWith("/notes", StringComparison.OrdinalIgnoreCase))
            {
                var parts = line.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 2)
                {
                    var topic = parts[1];
                    var notes = await memory.RecallNotesAsync(topic, 10);
                    var formatted = string.Join("\n---\n", notes.Select(n => $"[{n.Timestamp:O}] {n.Topic}\n{n.Content}"));
                    System.Console.WriteLine(formatted.Length == 0 ? "(no notes)" : formatted);
                    continue;
                }
            }

            var reply = await agent.RunAsync(line);
            System.Console.WriteLine(reply);
        }

        _logger.LogInformation("REPL session ended.");
    }
}
