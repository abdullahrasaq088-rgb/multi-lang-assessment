using System;

class SwitchMatch
{
    static string DayName(int dayNumber)
    {
        return dayNumber switch
        {
            1 => "Monday",
            2 => "Tuesday",
            3 => "Wednesday",
            4 => "Thursday",
            5 => "Friday",
            6 or 7 => "Weekend",
            _ => "Invalid day number"
        };
    }

    static void Main()
    {
        foreach (int day in new[] { 1, 6, 7, 9 })
            Console.WriteLine($"Day {day}: {DayName(day)}");
    }
}
