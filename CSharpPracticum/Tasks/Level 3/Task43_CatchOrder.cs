using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Пользовательское исключение для демонстрации порядка catch
/// </summary>
public class CustomException : Exception
{
    /// <summary>Конструктор исключения</summary>
    public CustomException(string message) : base(message) { }
}

/// <summary>
/// Задание 43: Множественные типы исключений и порядок catch
/// </summary>
public class Task43_CatchOrder : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "Множественные типы исключений, порядок catch";

    /// <summary>Описание задания</summary>
    public string Description => "Показать обработку FormatException, DivideByZeroException и CustomException от частного к общему.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Метод, который может бросить FormatException, DivideByZeroException или свой CustomException",
        "Несколько catch-блоков в правильном порядке (от частного к общему)",
        "Продемонстрировать все три сценария, в конце finally с выводом «завершено»",
        "Объяснить в комментарии, почему порядок catch важен"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "try / catch / finally, порядок блоков от наследников к базовому Exception";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        for (int scenario = 1; scenario <= 3; scenario++)
        {
            Console.WriteLine($"--- Сценарий {scenario} ---");
            RunScenario(scenario);
            Console.WriteLine();
        }
    }

    private void RunScenario(int scenario)
    {
        // ВАЖНО: Блоки catch проверяются сверху вниз. Сначала нужно ставить конкретные (частные)
        // исключения, а базовый класс Exception — самым последним. Если поставить catch (Exception)
        // первым, он перехватит все ошибки, и до нижних блоков управление никогда не дойдёт (будет ошибка компиляции).
        try
        {
            ThrowByScenario(scenario);
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"[FormatException]: Ошибка формата данных — {ex.Message}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"[DivideByZeroException]: Попытка деления на ноль — {ex.Message}");
        }
        catch (CustomException ex)
        {
            Console.WriteLine($"[CustomException]: Своя бизнес-ошибка — {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Exception]: Непредвиденная общая ошибка — {ex.Message}");
        }
        finally
        {
            Console.WriteLine("завершено");
        }
    }

    private void ThrowByScenario(int scenario)
    {
        switch (scenario)
        {
            case 1:
                int.Parse("не_число");
                break;
            case 2:
                int zero = 0;
                int res = 10 / zero;
                break;
            case 3:
                throw new CustomException("Нарушено правило проверки данных!");
        }
    }
}
