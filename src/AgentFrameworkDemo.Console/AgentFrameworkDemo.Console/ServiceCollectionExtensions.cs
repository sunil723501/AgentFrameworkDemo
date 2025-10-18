using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using AgentFrameworkDemo.Console.Services.Memory;
using AgentFrameworkDemo.Console.Services;
using AgentFrameworkDemo.Console.Tools;
using AgentFrameworkDemo.Console.Agents;
using AgentFrameworkDemo.Console.Demos;

namespace AgentFrameworkDemo.Console;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDemoServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Logging already configured in Program
        services.AddSingleton<IMemoryStore, InMemoryStore>();

        // Tools
        services.AddSingleton<CalculatorTool>();
        services.AddSingleton<WeatherTool>();
        services.AddHttpClient<GoogleCustomSearchClient>();
        services.AddSingleton<SearchTool>();
        services.AddHttpClient<SerpApiClient>();
        services.AddSingleton<SerpSearchTool>();

        // Agents and workflows
        services.AddSingleton<ResearchAgent>();
        services.AddSingleton<WriterAgent>();
        services.AddSingleton<ReviewAgent>();
        services.AddHttpClient<FoundryChatClient>();
        services.AddSingleton<AnalystAgent>();
        services.AddSingleton<MarketResearchWorkflow>();
        services.AddSingleton<HybridWorkflow>();

        // Demos
        services.AddSingleton<IDemo, Demo1Basic>();
        services.AddSingleton<IDemo, Demo2Team>();
        services.AddSingleton<IDemo, Demo3Foundry>();
        services.AddSingleton<IDemo, Demo4Analyst>();
        services.AddSingleton<IDemo, Demo5Market>();
        services.AddSingleton<IDemo, DemoRepl>();
        services.AddSingleton<IDemo, DemoHybrid>();
        services.AddSingleton<DemoOrchestrator>();

        return services;
    }
}
