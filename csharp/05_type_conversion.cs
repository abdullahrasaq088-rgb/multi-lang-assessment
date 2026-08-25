using System;

class TypeConversion
{
    static void Main()
    {
        Console.WriteLine("=== TYPE CONVERSION ===");
        int number = int.Parse("5") + 10;
        Console.WriteLine($"int.Parse(\"5\") + 10 = {number}");

        string text = "Age: " + 25.ToString();
        Console.WriteLine($"Integer to string: {text}");

        double pi = double.Parse("3.14");
        Console.WriteLine($"double.Parse(\"3.14\") * 2 = {pi * 2}");

        try { double.Parse("banana"); }
        catch (FormatException) { Console.WriteLine("Invalid conversion: \"banana\" cannot be converted to a number."); }

        try
        {
            Console.WriteLine("\"5\" + 1 = " + ("5" + 1));
            // In C#, this concatenates because the left operand is a string; it does not perform numeric addition.
        }
        catch (Exception) { Console.WriteLine("Conversion failed."); }
    }
}
