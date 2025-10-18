using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using AgentFrameworkDemo.Console.Agents;

namespace AgentFrameworkDemo.Console.Demos;

public class Demo3Foundry : IDemo
{
    private readonly ILogger<Demo3Foundry> _logger;
    private readonly IServiceProvider _sp;
    private readonly IConfiguration _cfg;
    public string Name => "foundry";

    public Demo3Foundry(ILogger<Demo3Foundry> logger, IServiceProvider sp, IConfiguration cfg)
    { _logger = logger; _sp = sp; _cfg = cfg; }

    public async Task RunAsync(string[]? args = null, CancellationToken ct = default)
    {
        _logger.LogInformation("=== Demo 3: Azure AI Foundry (Chat Completions) ===");
        var c = _cfg.GetSection("AzureAIFoundry");
        var endpoint = c["ProjectEndpoint"]; var deployment = c["ModelDeploymentName"]; var apiKey = c["ApiKey"];
        if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(deployment) || string.IsNullOrWhiteSpace(apiKey))
        {
            _logger.LogError("AzureAIFoundry settings missing. Please set AzureAIFoundry:ProjectEndpoint, AzureAIFoundry:ModelDeploymentName, AzureAIFoundry:ApiKey.");
            return;
        }
        var userPrompt = args?.Length > 0 ? string.Join(' ', args) : "In one paragraph, explain why multi-agent orchestration can help with complex tasks.";
        var client = _sp.GetRequiredService<FoundryChatClient>();
        var content = await client.CompleteAsync(new Uri(endpoint), deployment!, apiKey!,
            systemPrompt: "You are a concise production-ready assistant.",
            userPrompt: userPrompt, ct);
        _logger.LogInformation("Foundry Response:\n{Content}", content);
        _logger.LogInformation("Demo 3 completed!");
    }
}
