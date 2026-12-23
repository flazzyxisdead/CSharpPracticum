using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public class Task10_Sorting : ITask
{
    public string Title => "сортировка пузырьком + вставками";

    public string Description => "отсортировать массив двумя алгоритмами и замерить время работы";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "реализовать BubbleSort и InsertionSort отдельными методами без LINQ и Array.Sort",
        "замерить время каждого через Stopwatch на массиве 10 000 элементов",
        "вывести оба времени"
    };

    /// <summary>подсказка</summary>
    public string Hint => "System.Diagnostics.Stopwatch";

    /// <summary>Запуск</summary>
    public void Run()
    {
        int size = 10000;
        Random rnd = new Random();
        int[] baseArray = new int[size];

        for (int i = 0; i < size; i++)
        {
            baseArray[i] = rnd.Next(0, 100000);
        }

        int[] arr1 = new int[size];
        int[] arr2 = new int[size];
        Array.Copy(baseArray, arr1, size);
        Array.Copy(baseArray, arr2, size);

        Stopwatch sw = new Stopwatch();

        sw.Start();
        BubbleSort(arr1);
        sw.Stop();
        long timeBubble = sw.ElapsedMilliseconds;

        sw.Restart();
        InsertionSort(arr2);
        sw.Stop();
        long timeInsertion = sw.ElapsedMilliseconds;

        Console.WriteLine($"bubbleSort (10 000 элементов):    {timeBubble} мс");
        Console.WriteLine($"insertionSort (10 000 элементов): {timeInsertion} мс");
    }

    private void BubbleSort(int[] arr)
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            for (int j = 0; j < arr.Length - 1 - i; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
    }

    private void InsertionSort(int[] arr)
    {
        for (int i = 1; i < arr.Length; i++)
        {
            int current = arr[i];
            int j = i - 1;

            while (j >= 0 && arr[j] > current)
            {
                arr[j + 1] = arr[j];
                j--;
            }
            arr[j + 1] = current;
        }
    }
}
