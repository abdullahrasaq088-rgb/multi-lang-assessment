using System;

class Operators
{
    static bool NeverRuns() { Console.WriteLine("ERROR: short-circuit function ran"); return true; }

    static void Main()
    {
        int a = 5, b = 2;
        Console.WriteLine("=== ARITHMETIC ===");
        Console.WriteLine($"5 + 2 = {a + b}");
        Console.WriteLine($"5 - 2 = {a - b}");
        Console.WriteLine($"5 * 2 = {a * b}");
        Console.WriteLine($"5 / 2 = {a / b}");
        Console.WriteLine($"5 % 2 = {a % b}");
        Console.WriteLine($"(double)5 / 2 = {(double)a / b}");
        Console.WriteLine($"Math.Pow(5, 2) = {Math.Pow(a, b)}");

        Console.WriteLine("=== COMPARISON ===");
        Console.WriteLine($"5 == 5 = {5 == 5}");
        Console.WriteLine($"5 != 2 = {5 != 2}");
        Console.WriteLine($"5 > 2 = {5 > 2}");
        Console.WriteLine($"5 < 2 = {5 < 2}");
        Console.WriteLine($"5 >= 5 = {5 >= 5}");
        Console.WriteLine($"5 <= 2 = {5 <= 2}");
        // C# does not have JavaScript/PHP-style loose equality. == follows C# type/operator rules.

        Console.WriteLine("=== LOGICAL ===");
        Console.WriteLine($"true && false = {true && false}");
        Console.WriteLine($"true || false = {true || false}");
        Console.WriteLine($"!true = {!true}");
        Console.WriteLine($"false && NeverRuns() = {false && NeverRuns()}");
        Console.WriteLine("The function on the right did not execute because && short-circuits.");
    }
}
