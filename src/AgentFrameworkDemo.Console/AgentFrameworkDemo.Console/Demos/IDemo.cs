namespace AgentFrameworkDemo.Console.Demos;

public interface IDemo
{
    string Name { get; }
    Task RunAsync(string[]? args = null, CancellationToken ct = default);
}
