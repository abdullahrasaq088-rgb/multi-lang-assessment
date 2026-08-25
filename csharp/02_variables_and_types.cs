using System;

class VariablesAndTypes
{
    const int MaxScore = 100;

    static void ShowScope()
    {
        string localMessage = "I exist only inside this method.";
        Console.WriteLine($"Inside method: {localMessage}");
    }

    static void Main()
    {
        int age = 20;
        double height = 1.75;
        string name = "Rasaq";
        bool isStudent = true;
        Console.WriteLine("=== VARIABLES AND DATA TYPES ===");
        Console.WriteLine($"age = {age}, type = {age.GetType().Name}");
        Console.WriteLine($"height = {height}, type = {height.GetType().Name}");
        Console.WriteLine($"name = {name}, type = {name.GetType().Name}");
        Console.WriteLine($"isStudent = {isStudent}, type = {isStudent.GetType().Name}");
        Console.WriteLine($"constant MaxScore = {MaxScore}");
        // MaxScore = 90; // Compile-time error: a const field cannot be assigned to.
        ShowScope();
        // Console.WriteLine(localMessage); // Compile-time error: localMessage is out of scope.
    }
}
