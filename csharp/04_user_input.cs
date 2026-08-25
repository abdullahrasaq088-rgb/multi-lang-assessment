using System;

class UserInput
{
    static void Main()
    {
        Console.WriteLine("=== USER INPUT ===");
        Console.Write("Enter your name: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Enter your age: ");
        string ageText = Console.ReadLine() ?? "";
        Console.Write("Are you eligible? (yes/no): ");
        string answer = (Console.ReadLine() ?? "").Trim().ToLower();

        if (!int.TryParse(ageText, out int age))
        {
            Console.WriteLine("Invalid age: please enter a whole number.");
            return;
        }

        bool eligible;
        if (answer == "yes" || answer == "y") eligible = true;
        else if (answer == "no" || answer == "n") eligible = false;
        else { Console.WriteLine("Invalid yes/no answer. Using false."); eligible = false; }

        Console.WriteLine($"Hello {name}, at {age} you are eligible: {eligible.ToString().ToLower()}");
    }
}
