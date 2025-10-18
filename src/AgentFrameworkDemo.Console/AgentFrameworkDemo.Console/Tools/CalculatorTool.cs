using System.ComponentModel;

namespace AgentFrameworkDemo.Console.Tools;

public class CalculatorTool
{
    public string Name => "calculator";
    public string Description => "Performs basic mathematical calculations";

    [Description("Add two numbers")]
    public double Add(double a, double b) => a + b;

    [Description("Multiply two numbers")]
    public double Multiply(double a, double b) => a * b;

    [Description("Subtract two numbers")]
    public double Subtract(double a, double b) => a - b;

    [Description("Divide two numbers")]
    public double Divide(double a, double b) => b != 0 ? a / b : throw new DivideByZeroException();
}
