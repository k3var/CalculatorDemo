using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        var history = new List<string>();
        double[] numbers = { 12, 7, 3.5, 20 };

        for (int i = 0; i + 1 < numbers.Length; i++)
        {
            history.Add($"{numbers[i]} + {numbers[i + 1]} = {Add(numbers[i], numbers[i + 1])}");
            history.Add($"{numbers[i]} * {numbers[i + 1]} = {Multiply(numbers[i], numbers[i + 1])}");
        }

        Console.WriteLine(BuildReport(history));
        Console.WriteLine($"Characters in history: {CountCharacters(history)}");
        Console.WriteLine(Describe(Add(2, 3)));

        // Should be flagged by ESA002: counts everything just to ask "any?"
        static bool HasLargeValues(IEnumerable<double> values)
        {
            return values.Where(v => v > 10).Count() > 0;
        }

        // Should NOT be flagged: already uses Any()
        static bool HasNegativeValues(IEnumerable<double> values)
        {
            return values.Any(v => v < 0);
        }

        Console.WriteLine($"Large values present: {HasLargeValues(numbers)}");
    }

    static double Add(double a, double b) => a + b;
    static double Multiply(double a, double b) => a * b;

    // Should be flagged: string built with += inside a loop
    static string BuildReport(List<string> history)
    {
        string report = "";
        foreach (var entry in history)
            report += entry + "\n";
        return report;
    }

    // Should NOT be flagged: += on an int
    static int CountCharacters(List<string> history)
    {
        int total = 0;
        foreach (var entry in history)
            total += entry.Length;
        return total;
    }

    // Should NOT be flagged: a single concatenation outside a loop
    static string Describe(double result)
    {
        string text = "Result: ";
        text += result;
        return text;
    }
}