using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public class Task03_Calculator : ITask
{
    public string Title => "калькулятор с обработкой деления на ноль";

    public string Description => "принимает два числа и оператор (+, -, *, /), выводит результат.";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "использовать switch для оператора",
        "не допускать падения при делении на ноль",
        "некорректный оператор — вывести «Неизвестная операция»"
    };

    /// <summary>подсказка</summary>
    public string Hint => "double.TryParse, конструкция switch";

    /// <summary>запуск</summary>
    public void Run()
    {
        double a = ConsoleHelper.ReadDouble("введите первое число: ");
        Console.Write("введите оператор (+, -, *, /): ");
        string op = Console.ReadLine()?.Trim() ?? "";
        double b = ConsoleHelper.ReadDouble("введите второе число: ");

        switch (op)
        {
            case "+":
                Console.WriteLine($"результат: {a + b}");
                break;
            case "-":
                Console.WriteLine($"результат: {a - b}");
                break;
            case "*":
                Console.WriteLine($"результат: {a * b}");
                break;
            case "/":
                if (b == 0)
                {
                    Console.WriteLine("ошибка: деление на ноль!");
                }
                else
                {
                    Console.WriteLine($"результат: {a / b}");
                }
                break;
            default:
                Console.WriteLine("неизвестная операция");
                break;
        }
    }
}
