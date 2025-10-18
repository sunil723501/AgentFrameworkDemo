using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using AgentFrameworkDemo.Console.Demos;
using AgentFrameworkDemo.Console; // for AddDemoServices extension

var builder = Host.CreateApplicationBuilder(args);
builder.Configuration.AddJsonFile("appsettings.json", optional: true);
builder.Logging.AddConsole();

// Register all app services
builder.Services.AddDemoServices(builder.Configuration);

var host = builder.Build();
var logger = host.Services.GetRequiredService<ILogger<Program>>();
var orchestrator = host.Services.GetRequiredService<DemoOrchestrator>();

var mode = args.FirstOrDefault()?.ToLowerInvariant();
var extraArgs = args.Skip(1).ToArray();
logger.LogInformation("Starting demo mode: {Mode}", mode ?? "demo1");

await orchestrator.RunAsync(mode, extraArgs);

logger.LogInformation("Finished demo mode: {Mode}", mode ?? "demo1");
