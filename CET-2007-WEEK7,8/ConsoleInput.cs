
using System;

public class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            int value;

            if (int.TryParse(Console.ReadLine(), out value))
                return value;

            Console.WriteLine("Please enter a whole number.");
        }
    }

    public static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            double value;

            if (double.TryParse(Console.ReadLine(), out value))
                return value;

            Console.WriteLine("Please enter a valid number.");
        }
    }

    public static string ReadText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine();
    }
}
