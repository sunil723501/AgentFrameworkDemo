using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using AgentFrameworkDemo.Console.Agents;
using AgentFrameworkDemo.Console.Services.Memory;
using AgentFrameworkDemo.Console.Tools;

namespace AgentFrameworkDemo.Console.Demos;

public class Demo1Basic : IDemo
{
    private readonly ILogger<Demo1Basic> _logger;
    private readonly IServiceProvider _sp;
    public string Name => "demo1";

    public Demo1Basic(ILogger<Demo1Basic> logger, IServiceProvider sp)
    { _logger = logger; _sp = sp; }

    public async Task RunAsync(string[]? args = null, CancellationToken ct = default)
    {
        _logger.LogInformation("=== Demo 1: Basic Agent Setup ===");

        var calculatorTool = _sp.GetRequiredService<CalculatorTool>();
        var weatherTool = _sp.GetRequiredService<WeatherTool>();
        var searchTool = _sp.GetRequiredService<SearchTool>();
        var memory = _sp.GetRequiredService<IMemoryStore>();

        var agent = new DemoAgent("Assistant", "You are a helpful assistant with calculation and weather abilities.", memory)
            .WithTool(calculatorTool)
            .WithTool(weatherTool)
            .WithTool(searchTool);

        var hello = await agent.RunAsync("Hello, what can you help with?");
        _logger.LogInformation("Chat: {Hello}", hello);

        var calcPrompt = "What is 15 * 23 + 100?";
        var calcResult = await agent.RunAsync(calcPrompt);
        _logger.LogInformation("Calc: {Prompt} => {Result}", calcPrompt, calcResult);

        var weatherPrompt = "Give me the weather in Seattle";
        var weather = await agent.RunAsync(weatherPrompt);
        _logger.LogInformation("Weather: {Weather}", weather);

        var searchPrompt = "search: latest trends in renewable energy 2025";
        var searchOut = await agent.RunAsync(searchPrompt);
        _logger.LogInformation("Search: {Search}", searchOut);

        var recall = await agent.RunAsync("/recall");
        _logger.LogInformation("Recall: {Recall}", recall);

        _logger.LogInformation("Demo 1 completed!");
    }
}
