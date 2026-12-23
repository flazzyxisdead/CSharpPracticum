namespace CSharpPracticum.Common;

/// <summary>
/// доп методы для ввода данных с консоли
/// </summary>
public static class ConsoleHelper
{
    /// <summary>
    /// ввод целого числа
    /// </summary>
    public static int ReadInt(string message)
    {
        while (true)
        {
            Console.Write(message);
            if (int.TryParse(Console.ReadLine(), out int number))
            {
                return number;
            }
            Console.WriteLine("ошибка: введите корректное целое число");
        }
    }

    /// <summary>
    /// ввод дробного числа
    /// </summary>
    public static double ReadDouble(string message)
    {
        while (true)
        {
            Console.Write(message);
            if (double.TryParse(Console.ReadLine(), out double number))
            {
                return number;
            }
            Console.WriteLine("ошибка: введите корректное число");
        }
    }
}
