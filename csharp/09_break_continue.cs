using System;

class BreakContinue
{
    static void Main()
    {
        Console.WriteLine("=== BREAK AND CONTINUE ===");
        for (int number = 1; number <= 20; number++)
        {
            if (number % 3 == 0) { Console.WriteLine($"Skipped {number}: multiple of 3"); continue; }
            if (number == 15) { Console.WriteLine("Reached 15: breaking the loop"); break; }
            Console.WriteLine($"Printed {number}");
        }

        Console.WriteLine("=== SEARCH ===");
        string[] items = { "Python", "JavaScript", "PHP", "C#", "Git" };
        string target = "PHP";
        bool found = false;
        foreach (string item in items)
        {
            if (item == target) { found = true; break; }
        }
        Console.WriteLine($"{target} found: {found}");
    }
}
