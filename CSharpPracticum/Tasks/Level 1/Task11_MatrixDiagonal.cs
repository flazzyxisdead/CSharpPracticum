using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public class Task11_MatrixDiagonal : ITask
{
    public string Title => "диагональ матрицы N×N";

    public string Description => "гнайти сумму элементов главной диагонали квадратной матрицы N×N";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "размер N вводится пользователем (минимум 2)",
        "матрица заполняется случайными числами",
        "сумма считается без LINQ в одном цикле for",
        "вывести саму матрицу и сумму"
    };

    /// <summary>подсказка</summary>
    public string Hint => "двумерный массив int[,], элементы диагонали matrix[i, i]";

    /// <summary>Запуск</summary>
    public void Run()
    {
        int n = 0;
        while (n < 2)
        {
            n = ConsoleHelper.ReadInt("введи размер матрицы N (не меньше 2): ");
            if (n < 2)
            {
                Console.WriteLine("размер должен быть минимум 2");
            }
        }

        int[,] matrix = new int[n, n];
        Random rnd = new Random();

        Console.WriteLine("\nматрица:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                matrix[i, j] = rnd.Next(1, 20);
                Console.Write($"{matrix[i, j],4}");
            }
            Console.WriteLine();
        }

        int sum = 0;
        for (int i = 0; i < n; i++)
        {
            sum += matrix[i, i];
        }

        Console.WriteLine($"\nсумма главной диагонали: {sum}");
    }
}
