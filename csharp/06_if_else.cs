using System;

class IfElse
{
    static void GradeScore(int score)
    {
        string grade;
        if (score >= 90) grade = "A";
        else if (score >= 80) grade = "B";
        else if (score >= 70) grade = "C";
        else if (score >= 60) grade = "D";
        else grade = "F";

        if (grade != "F")
        {
            if (score >= 75) Console.WriteLine($"Score {score}: Grade {grade}, Pass");
            else Console.WriteLine($"Score {score}: Grade {grade}, Pass");
        }
        else Console.WriteLine($"Score {score}: Grade {grade}, Fail");
    }

    static void EvenOrOdd(int number)
    {
        string result = number % 2 == 0 ? "Even" : "Odd";
        Console.WriteLine($"{number} is {result}");
    }

    static void Main()
    {
        GradeScore(92);
        GradeScore(55);
        EvenOrOdd(8);
        EvenOrOdd(7);
    }
}
