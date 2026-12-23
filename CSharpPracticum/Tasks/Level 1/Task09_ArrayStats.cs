using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public class Task09_ArrayStats : ITask
{
    public string Title => "массивы: min/max/sum/avg";

    public string Description => "для массива чисел найти минимум, максимум, сумму и среднее без использования LINQ";

    /// <summary>ттребования</summary>
    public string[] Requirements => new[]
    {
        "заполнить массив случайными числами 1–100 (размер 20)",
        "реализовать без LINQ (Min/Max/Sum/Average запрещены)",
        "оформить 4 отдельных метода",
        "пустой массив — обработать без падения"
    };

    /// <summary>подсказка</summary>
    public string Hint => "System.Random, циклы for / foreach";

    /// <summary>запуск</summary>
    public void Run()
    {
        Random rnd = new Random();
        int[] numbers = new int[20];

        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = rnd.Next(1, 101);
        }

        Console.WriteLine("массив: " + string.Join(", ", numbers));
        Console.WriteLine($"минимум:  {FindMin(numbers)}");
        Console.WriteLine($"максимум: {FindMax(numbers)}");
        Console.WriteLine($"сумма:    {FindSum(numbers)}");
        Console.WriteLine($"среднее:  {FindAverage(numbers):F2}");
    }

    private int FindMin(int[] arr)
    {
        if (arr.Length == 0) return 0;

        int min = arr[0];
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] < min)
            {
                min = arr[i];
            }
        }
        return min;
    }

    private int FindMax(int[] arr)
    {
        if (arr.Length == 0) return 0;

        int max = arr[0];
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > max)
            {
                max = arr[i];
            }
        }
        return max;
    }

    private int FindSum(int[] arr)
    {
        int sum = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            sum += arr[i];
        }
        return sum;
    }

    private double FindAverage(int[] arr)
    {
        if (arr.Length == 0) return 0;
        return (double)FindSum(arr) / arr.Length;
    }
}
