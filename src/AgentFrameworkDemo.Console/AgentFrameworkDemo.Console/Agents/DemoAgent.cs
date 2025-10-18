namespace AgentFrameworkDemo.Console.Agents;

using AgentFrameworkDemo.Console.Tools;
using AgentFrameworkDemo.Console.Services.Memory;

// Lightweight demo agent to simulate tool usage without external packages
public class DemoAgent
{
    public string Name { get; }
    public string Instructions { get; }

    private readonly List<object> _tools = new();
    private CalculatorTool? _calculator;
    private WeatherTool? _weather;
    private SearchTool? _search;
    private readonly IMemoryStore? _memory;
    private readonly string _threadId;

    public DemoAgent(string name, string instructions, IMemoryStore? memory = null, string? threadId = null)
    {
        Name = name;
        Instructions = instructions;
        _memory = memory;
        _threadId = threadId ?? Guid.NewGuid().ToString("n");
    }

    public DemoAgent WithTool(object tool)
    {
        _tools.Add(tool);
        if (tool is CalculatorTool c) _calculator = c;
        if (tool is WeatherTool w) _weather = w;
        if (tool is SearchTool s) _search = s;
        return this;
    }

    public async Task<string> RunAsync(string input)
    {
        if (_memory != null)
        {
            await _memory.AddMessageAsync(_threadId, role: "user", content: input);
        }

        // Memory recall command
        if (input.Equals("/recall", StringComparison.OrdinalIgnoreCase) && _memory != null)
        {
            var last = await _memory.GetRecentMessagesAsync(_threadId, 5);
            var recap = string.Join("\n", last.OrderBy(m => m.Timestamp).Select(m => $"[{m.Role}] {m.Content}"));
            var out1 = $"Recent memory (last 5):\n{recap}";
            await _memory.AddMessageAsync(_threadId, role: "assistant", content: out1);
            return out1;
        }

        // Search prefix
        if (_search != null && input.StartsWith("search:", StringComparison.OrdinalIgnoreCase))
        {
            var query = input.Substring("search:".Length).Trim();
            var out2 = await _search.SearchAsync(query);
            if (_memory != null) await _memory.AddNoteAsync("search", $"{query} -> {(out2.Length > 200 ? out2[..200] + "..." : out2)}");
            if (_memory != null) await _memory.AddMessageAsync(_threadId, role: "assistant", content: out2);
            return out2;
        }

        // Extremely simplified parser to trigger our tools for the demo
        if (_calculator != null && (input.Contains("*") || input.Contains("+")))
        {
            try
            {
                // Only handle pattern like "A * B + C" or "A + B"
                var expr = input.Replace("?", string.Empty);
                double value = 0;
                if (expr.Contains("*"))
                {
                    var parts = expr.Split("*");
                    if (parts.Length >= 2)
                    {
                        var left = double.Parse(new string(parts[0].Where(ch => char.IsDigit(ch) || ch == '.' || ch == '-').ToArray()));
                        var rightPlus = parts[1];
                        if (rightPlus.Contains("+"))
                        {
                            var parts2 = rightPlus.Split("+");
                            var multRight = double.Parse(new string(parts2[0].Where(ch => char.IsDigit(ch) || ch == '.' || ch == '-').ToArray()));
                            var add = double.Parse(new string(parts2[1].Where(ch => char.IsDigit(ch) || ch == '.' || ch == '-').ToArray()));
                            value = _calculator!.Multiply(left, multRight);
                            value = _calculator!.Add(value, add);
                        }
                        else
                        {
                            var multRight = double.Parse(new string(rightPlus.Where(ch => char.IsDigit(ch) || ch == '.' || ch == '-').ToArray()));
                            value = _calculator!.Multiply(left, multRight);
                        }
                    }
                }
                else if (expr.Contains("+"))
                {
                    var parts = expr.Split("+");
                    if (parts.Length >= 2)
                    {
                        var a = double.Parse(new string(parts[0].Where(ch => char.IsDigit(ch) || ch == '.' || ch == '-').ToArray()));
                        var b = double.Parse(new string(parts[1].Where(ch => char.IsDigit(ch) || ch == '.' || ch == '-').ToArray()));
                        value = _calculator!.Add(a, b);
                    }
                }
                var out3 = value.ToString();
                if (_memory != null) await _memory.AddMessageAsync(_threadId, role: "assistant", content: out3);
                return out3;
            }
            catch
            {
                // ignore parsing issues in demo
            }
        }

        if (_weather != null && input.Contains("weather", StringComparison.OrdinalIgnoreCase))
        {
            var location = "Seattle";
            // naive extraction
            var tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var idx = Array.FindIndex(tokens, t => t.Equals("in", StringComparison.OrdinalIgnoreCase));
            if (idx >= 0 && idx < tokens.Length - 1)
            {
                location = tokens[idx + 1].TrimEnd('.', '?', '!' );
            }
            var info = _weather!.GetCurrent(location);
            var out4 = $"Weather -> Location: {info.Location}, TempC: {info.TemperatureC}, Conditions: {info.Conditions}";
            if (_memory != null) await _memory.AddMessageAsync(_threadId, role: "assistant", content: out4);
            return out4;
        }

        var fallback = $"{Name}: I can help with calculations, web search, and weather. Try 'What is 15 * 23 + 100?', 'search: latest trends in renewable energy 2025', '/recall', or 'weather in Seattle'.";
        if (_memory != null) await _memory.AddMessageAsync(_threadId, role: "assistant", content: fallback);
        return fallback;
    }
}
