using System.ComponentModel;
using MathEvaluation;
using MathEvaluation.Context;
using Microsoft.SemanticKernel;

namespace DotAgent.gRPC.Application.Plugins;

public class MathPlugin
{
    [KernelFunction, Description("Evaluate a standard math expression (arithmetic, trig, log, etc.). Examples: '2 + 3 * sin(pi/6)', 'sqrt(144) + log(100)'")]
    public string Evaluate(
        [Description("A mathematical expression to evaluate, e.g. 'sqrt(2) * cos(pi)'")] string expression)
    {
        Console.WriteLine();
        Console.WriteLine($"###Evaluating expression: {expression}");
        try
        {
            var result = new MathExpression(expression, new ScientificMathContext()).Evaluate();
            return result.ToString("G");
        }
        catch (Exception ex)
        {
            return $"[MathPlugin] Error: {ex.Message}";
        }
    }

    [KernelFunction, Description("Evaluate a complex-number math expression. Supports complex literals like '3+2i', complex trig, arctan, etc. Example: 'sin(2 + 3i) * arctan(4i)/(1 - 6i)'")]
    public string EvaluateComplex(
        [Description("A complex math expression, e.g. 'sin(2 + 3i) * arctan(4i)/(1 - 6i)'")] string expression)
    {
        Console.WriteLine();
        Console.WriteLine($"###Evaluating complex expression: {expression}");
        try
        {
            var result = new MathExpression(expression, new ComplexScientificMathContext()).EvaluateComplex();
            return result.ToString("G");
        }
        catch (Exception ex)
        {
            return $"[MathPlugin] Error: {ex.Message}";
        }
    }
}
