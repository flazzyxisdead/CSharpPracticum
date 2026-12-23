using CSharpPracticum.Common;

namespace CSharpPracticum.Menu;

/// <summary>
/// выбор заданий внутри выбранного уровня
/// </summary>
public class LevelMenu
{
    private readonly string _levelName;
    private readonly List<ITask> _tasks;

    /// <summary>
    /// конструктор меню уровня
    /// </summary>
    public LevelMenu(string levelName, List<ITask> tasks)
    {
        _levelName = levelName;
        _tasks = tasks;
    }

    /// <summary>
    /// отображение списка заданий уровня
    /// </summary>
    public void Show()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"--- {_levelName} ---");
            for (int i = 0; i < _tasks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_tasks[i].Title}");
            }
            Console.WriteLine("0. назад (или 'q')");
            Console.Write("\nвыбери задание: ");

            string input = Console.ReadLine()?.Trim().ToLower() ?? "";
            if (input == "0" || input == "q")
            {
                return;
            }

            if (int.TryParse(input, out int index) && index >= 1 && index <= _tasks.Count)
            {
                RunTask(_tasks[index - 1], index);
            }
            else
            {
                Console.WriteLine("нет такого. нажми enter...");
                Console.ReadLine();
            }
        }
    }

    private void RunTask(ITask task, int number)
    {
        Console.Clear();
        Console.WriteLine("==================================================");
        Console.WriteLine($"задание {number}. {task.Title}");
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine($"описание:\n  {task.Description}\n");
        Console.WriteLine("требования:");
        foreach (string req in task.Requirements)
        {
            Console.WriteLine($"  - {req}");
        }
        Console.WriteLine($"\nподсказка: {task.Hint}");
        Console.WriteLine("--------------------------------------------------");

        task.Run();

        Console.WriteLine("\n--------------------------------------------------");
        Console.WriteLine("энтер для возврата назад...");
        Console.ReadLine();
    }
}
