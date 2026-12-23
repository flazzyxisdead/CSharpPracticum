using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public class Task22_ParamsCalculator : ITask
{
    public string Title => "математика с переменной длиной (params)";

    public string Description => "написать методы Sum, Average, Min, Max с использованием params double[]";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "реализовать методы Sum, Average, Min, Max с параметром params double[] numbers",
        "если аргументов нет (пустой вызов) — вернуть 0, не падать",
        "продемонстрировать вызов с 0, 1 и 5 аргументами"
    };

    /// <summary>подсказка</summary>
    public string Hint => "ключевое слово params, проверка numbers.Length == 0";

    /// <summary>хапуск</summary>
    public void Run()
    {
        Console.WriteLine("1. вызов без аргументов ():");
        PrintStats();

        Console.WriteLine("\n2. вызов с 1 аргументом (15.5):");
        PrintStats(15.5);

        Console.WriteLine("\n3. вызов с 5 аргументами (10, 25.5, 4, 80, 12.5):");
        PrintStats(10, 25.5, 4, 80, 12.5);
    }

    private void PrintStats(params double[] numbers)
    {
        Console.WriteLine($"   sum = {Sum(numbers)}, average = {Average(numbers):F2}, min = {Min(numbers)}, max = {Max(numbers)}");
    }

    private double Sum(params double[] numbers)
    {
        if (numbers.Length == 0) return 0;

        double sum = 0;
        foreach (double n in numbers)
        {
            sum += n;
        }
        return sum;
    }

    private double Average(params double[] numbers)
    {
        if (numbers.Length == 0) return 0;
        return Sum(numbers) / numbers.Length;
    }

    private double Min(params double[] numbers)
    {
        if (numbers.Length == 0) return 0;

        double min = numbers[0];
        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] < min) min = numbers[i];
        }
        return min;
    }

    private double Max(params double[] numbers)
    {
        if (numbers.Length == 0) return 0;

        double max = numbers[0];
        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] > max) max = numbers[i];
        }
        return max;
    }
}
