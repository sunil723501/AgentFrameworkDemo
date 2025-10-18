# Agent Framework Demo (Console, .NET 9)

This repo contains a console app showing production-style agent patterns:
- Basic agent with tools
- Multi-agent orchestration (research ? writer ? review)
- Azure AI Foundry chat completions
- Analyst agent (Foundry + SerpAPI)
- Market research workflow (Foundry + SerpAPI + memory)
- Hybrid scenario (combines most agents)
- Memory with interactive REPL

## Prerequisites
- .NET 9 SDK
- Optional APIs (enable the demos that need them):
  - Azure AI Foundry (GPT-4o deployment) – endpoint, deployment name, API key
  - SerpAPI – API key (preferred)
  - Google Custom Search – API key and CX (optional fallback)

## Configuration
The app reads from environment variables (preferred) or `appsettings.json`.

Environment variables (Windows PowerShell, current session):
```powershell
$env:AzureAIFoundry__ProjectEndpoint="https://<your-project>.<region>.api.azureai.azure.com"
$env:AzureAIFoundry__ModelDeploymentName="gpt-4o"
$env:AzureAIFoundry__ApiKey="<your-foundry-key>"
$env:SerpAPI__ApiKey="<your-serpapi-key>"
# Optional fallback
$env:GoogleCSE__ApiKey="<your-google-cse-key>"
$env:GoogleCSE__Cx="<your-google-cse-cx>"
```

Environment variables (bash/zsh):
```bash
export AzureAIFoundry__ProjectEndpoint="https://<your-project>.<region>.api.azureai.azure.com"
export AzureAIFoundry__ModelDeploymentName="gpt-4o"
export AzureAIFoundry__ApiKey="<your-foundry-key>"
export SerpAPI__ApiKey="<your-serpapi-key>"
# Optional fallback
export GoogleCSE__ApiKey="<your-google-cse-key>"
export GoogleCSE__Cx="<your-google-cse-cx>"
```

Tip: avoid committing secrets in `appsettings.json`.

## Build
```bash
 dotnet build src/AgentFrameworkDemo.Console/AgentFrameworkDemo.Console/AgentFrameworkDemo.Console.csproj
```

## Run Demos
All demos are run from the console project. Append a mode argument to choose a scenario.

Base command:
```bash
 dotnet run --project src/AgentFrameworkDemo.Console/AgentFrameworkDemo.Console/AgentFrameworkDemo.Console.csproj -- <mode> [args...]
```

Modes:
- `demo1` (default): Basic agent with tools and memory
  - Shows greeting, calculator, weather, web search, then `/recall` (last 5 turns)
- `demo2`: Multi-agent team (research ? writer ? review) — prefers SerpAPI, falls back to Google CSE if configured
- `foundry`: Azure AI Foundry chat completions sanity check
- `analyst` [topic...]: Analyst agent (Foundry + SerpAPI) – plan ? research ? feedback
  - Example: `-- analyst Opportunities in green hydrogen in 2025`
- `market` <topic> [region...]: Market research workflow (sectioned report with citations)
  - Example: `-- market "AI in Healthcare" "North America"`
- `hybrid` <topic> [region...]: Hybrid workflow (analyst + research + market + writer + review)
  - Example: `-- hybrid Retail analytics Europe`
- `repl`: Interactive session to test memory and tools

Examples:
```bash
# Basic (default)
dotnet run --project src/AgentFrameworkDemo.Console/AgentFrameworkDemo.Console/AgentFrameworkDemo.Console.csproj

# Team
dotnet run --project src/AgentFrameworkDemo.Console/AgentFrameworkDemo.Console/AgentFrameworkDemo.Console.csproj -- demo2

# Foundry
dotnet run --project src/AgentFrameworkDemo.Console/AgentFrameworkDemo.Console/AgentFrameworkDemo.Console.csproj -- foundry

# Analyst (Foundry + SerpAPI)
dotnet run --project src/AgentFrameworkDemo.Console/AgentFrameworkDemo.Console/AgentFrameworkDemo.Console.csproj -- analyst Opportunities in green hydrogen in 2025

# Market research
dotnet run --project src/AgentFrameworkDemo.Console/AgentFrameworkDemo.Console/AgentFrameworkDemo.Console.csproj -- market "AI in Healthcare" "North America"

# Hybrid
dotnet run --project src/AgentFrameworkDemo.Console/AgentFrameworkDemo.Console/AgentFrameworkDemo.Console.csproj -- hybrid "AI in Retail" Europe

# REPL (interactive)
dotnet run --project src/AgentFrameworkDemo.Console/AgentFrameworkDemo.Console/AgentFrameworkDemo.Console.csproj -- repl
```

## REPL Commands (Memory Test)
- `/recall` – show last 5 thread messages
- `/notes <topic>` – list saved notes for a topic (e.g., `search`, `plan`, `research`, `feedback`, `final`, `market-report`, `hybrid-*`)
- `/quit` – exit the session

## Troubleshooting
- Foundry 401/403: check the endpoint/region, deployment name, and API key.
- SerpAPI 401: verify the API key, ensure the account is active, and that your IP is not blocked. The app now surfaces SerpAPI errors instead of crashing.
- Missing keys: set environment variables or `appsettings.json` values.
- Quotas: SerpAPI/Google CSE plans can limit requests; reduce usage or switch engines.

## Project Structure (key parts)
- `Program.cs`: minimal host; dispatches to demos via `DemoOrchestrator`
- `ServiceCollectionExtensions`: DI registrations
- `Demos`: concrete demos implementing `IDemo`
- `Agents`: core agents and workflows (`DemoAgent`, `TeamAgents`, `AnalystAgent`, `MarketResearchWorkflow`, `HybridWorkflow`, `FoundryChatClient`)
- `Tools`: `CalculatorTool`, `WeatherTool`, `SearchTool` (Google CSE), `SerpSearchTool` (SerpAPI)
- `Services/Memory`: `IMemoryStore`, `InMemoryStore`

## Notes
- Replace `InMemoryStore` with a persistent store (Redis/Cosmos/etc.) for production.
- Add rate limits/retries/timeouts around HTTP calls for resilience.
