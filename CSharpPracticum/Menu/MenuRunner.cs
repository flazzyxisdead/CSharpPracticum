using CSharpPracticum.Common;
using CSharpPracticum.Tasks.Level1;

namespace CSharpPracticum.Menu;

/// <summary>
/// меню практикума
/// </summary>
public class MenuRunner
{
    private readonly LevelMenu _level1Menu;

    /// <summary>
    /// инициализация меню и регистрация заданий
    /// </summary>
    public MenuRunner()
    {
        var level1Tasks = new List<ITask>
        {
            // сюда таски по одному
            new Task01_HelloWorld(),
            new Task02_Primitives(),
            new Task03_Calculator(),
            new Task04_EvenCheck(),
            new Task05_MultiplicationTable(),
            new Task06_DigitSum(),
            new Task07_StringReverse(),
            new Task08_FizzBuzz(),
            new Task09_ArrayStats(),
            new Task10_Sorting(),
            new Task11_MatrixDiagonal(),
            new Task12_Palindrome(),
            new Task13_WordFrequency(),
            new Task14_AgeCalculator(),
            new Task15_GitBasics()
        };

        _level1Menu = new LevelMenu("уровень 1: базовый", level1Tasks);
    }

    /// <summary>
    /// запуск главного цикла меню
    /// </summary>
    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== практикум по C# ===");
            Console.WriteLine("1. уровень 1 — базовый (задания 1–15)");
            Console.WriteLine("2. уровень 2 — средний (задания 16–35)");
            Console.WriteLine("3. уровень 3 — продвинутый (задания 36–50)");
            Console.WriteLine("0. выход (или 'q')");
            Console.Write("\nвыберите уровень: ");

            string input = Console.ReadLine()?.Trim().ToLower() ?? "";
            switch (input)
            {
                case "1":
                    _level1Menu.Show();
                    break;
                case "2":
                case "3":
                    Console.WriteLine("уровень пока в разработке. нажмите enter...");
                    Console.ReadLine();
                    break;
                case "0":
                case "q":
                    return;
                default:
                    Console.WriteLine("неверный ввод. Нажмите enter...");
                    Console.ReadLine();
                    break;
            }
        }
    }
}
