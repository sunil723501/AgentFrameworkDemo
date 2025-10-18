using System.ComponentModel;

namespace AgentFrameworkDemo.Console.Tools;

public record WeatherInfo(string Location, double TemperatureC, string Conditions);

public class WeatherTool
{
    public string Name => "weather";
    public string Description => "Provides simple weather information for a location (mocked).";

    [Description("Get current weather for a location")] 
    public WeatherInfo GetCurrent(string location)
    {
        // Mocked data for demo purposes
        var rand = new Random(location.GetHashCode());
        var temp = rand.Next(-5, 35) + rand.NextDouble();
        var conditions = new[] { "Sunny", "Cloudy", "Rain", "Windy", "Snow" }[rand.Next(0, 5)];
        return new WeatherInfo(location, Math.Round(temp, 1), conditions);
    }
}
