using System.Globalization;

namespace WarehouseIoT.Core;

public static class ConsoleUi
{
    public static void Header(string title)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(title.ToUpperInvariant());
        Console.WriteLine(new string('═', Math.Min(70, title.Length + 8)));
        Console.ResetColor();
    }

    public static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var value = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Error("Значение не может быть пустым.");
        }
    }

    public static int ReadInt(string prompt, int minimum = 0)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out var value) && value >= minimum)
            {
                return value;
            }

            Error($"Введите целое число не меньше {minimum}.");
        }
    }

    public static double ReadDouble(string prompt, double minimum, double maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            var raw = Console.ReadLine()?.Replace(',', '.');
            if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) &&
                value >= minimum && value <= maximum)
            {
                return value;
            }

            Error($"Введите число от {minimum} до {maximum}.");
        }
    }

    public static void Error(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void Success(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void WaitForKey()
    {
        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
        Console.ReadKey(intercept: true);
    }
}

