using System;

class Loops
{
    static void Main()
    {
        Console.WriteLine("=== FOR LOOP ===");
        for (int number = 1; number <= 10; number++) Console.WriteLine(number);

        Console.WriteLine("=== WHILE LOOP ===");
        int total = 0, number2 = 1;
        while (number2 <= 100) { total += number2; number2++; }
        Console.WriteLine($"Sum 1 to 100 = {total}");

        Console.WriteLine("=== ARRAY WITH INDEX ===");
        string[] items = { "Python", "JavaScript", "PHP", "C#", "Git" };
        for (int index = 0; index < items.Length; index++) Console.WriteLine($"Index {index}: {items[index]}");

        Console.WriteLine("=== NESTED LOOP ===");
        for (int row = 1; row <= 5; row++)
        {
            for (int column = 1; column <= 5; column++) Console.Write($"{row * column}\t");
            Console.WriteLine();
        }
    }
}
