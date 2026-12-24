using CSharpPracticum.Common;
using CSharpPracticum.Database;
using CSharpPracticum.Tasks.Level1;
using CSharpPracticum.Tasks.Level2;
using CSharpPracticum.Tasks.Level3;

namespace CSharpPracticum.Menu;

/// <summary>
/// Главное меню практикума
/// </summary>
public class MenuRunner
{
    private readonly LevelMenu _level1Menu;
    private readonly LevelMenu _level2Menu;
    private readonly LevelMenu _level3Menu;
    private readonly LevelMenu _dbMenu;

    /// <summary>
    /// Инициализация меню и регистрация заданий
    /// </summary>
    public MenuRunner()
    {
        var level1Tasks = new List<ITask>
        {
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

        var level2Tasks = new List<ITask>
        {
            new Task16_StringExtensions(),
            new Task17_StringBuilderBenchmark(),
            new Task18_TryParseVsTryCatch(),
            new Task19_CustomStackQueue(),
            new Task20_Generics(),
            new Task21_EnumSwitch(),
            new Task22_ParamsCalculator(),
            new Task23_NullableDemo(),
            new Task24_AnimalsOop(),
            new Task25_ShapesSorting(),
            new Task26_StructVsClass(),
            new Task27_SingletonLogger(),
            new Task28_LinqQueries(),
            new Task29_DelegatesEvents(),
            new Task30_FileIo(),
            new Task31_JsonXmlSerialization(),
            new Task32_RegexValidation(),
            new Task33_CustomAttributeReflection(),
            new Task34_CustomException(),
            new Task35_GitAdvanced()
        };

        var level3Tasks = new List<ITask>
        {
            new Task36_ListDuplicates(),
            new Task37_FibonacciMemo(),
            new Task38_ListVsLinkedList(),
            new Task39_YieldEvenGenerator(),
            new Task40_AsyncDownload(),
            new Task41_TaskWhenAll(),
            new Task42_CancellationToken(),
            new Task43_CatchOrder(),
            new Task44_TodoListJson(),
            new Task45_LibraryAndTests(),
            new Task46_GitStash(),
            new Task47_GitRebaseSquash(),
            new Task48_GitTags(),
            new Task49_GitReflog(),
            new Task50_GitBisect()
        };

        var dbTasks = new List<ITask>
        {
            new DbTask28_SelectEmployees(),
            new DbTask29_InsertEmployee(),
            new DbTask30_DepartmentReport()
        };

        _level1Menu = new LevelMenu("Уровень 1: Базовый", level1Tasks);
        _level2Menu = new LevelMenu("Уровень 2: Средний", level2Tasks);
        _level3Menu = new LevelMenu("Уровень 3: Продвинутый", level3Tasks);
        _dbMenu = new LevelMenu("Практикум по БД (задания 28–30)", dbTasks);
    }

    /// <summary>
    /// Запуск главного цикла меню
    /// </summary>
    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Практикум по C# ===");
            Console.WriteLine("1. Уровень 1 — Базовый (задания 1–15)");
            Console.WriteLine("2. Уровень 2 — Средний (задания 16–35)");
            Console.WriteLine("3. Уровень 3 — Продвинутый (задания 36–50)");
            Console.WriteLine("4. Практикум по БД (задания 28–30)");
            Console.WriteLine("0. Выход (или 'q')");
            Console.Write("\nВыберите уровень: ");

            string input = Console.ReadLine()?.Trim().ToLower() ?? "";
            switch (input)
            {
                case "1":
                    _level1Menu.Show();
                    break;
                case "2":
                    _level2Menu.Show();
                    break;
                case "3":
                    _level3Menu.Show();
                    break;
                case "4":
                    _dbMenu.Show();
                    break;
                case "0":
                case "q":
                    return;
                default:
                    Console.WriteLine("Неверный ввод. Нажмите Enter...");
                    Console.ReadLine();
                    break;
            }
        }
    }
}
