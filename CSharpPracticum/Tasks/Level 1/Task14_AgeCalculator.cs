using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public class Task14_AgeCalculator : ITask
{
    public string Title => "возраст по дате рождения";

    public string Description => "по дате рождения вычислить точный возраст в годах, месяцах и днях";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "ввод даты через DateTime.TryParse",
        "учесть, что день рождения в этом году мог ещё не наступить",
        "вывести «X лет, Y месяцев, Z дней»",
        "некорректная дата — сообщение об ошибке, не падать"
    };

    /// <summary>подсказка</summary>
    public string Hint => "DateTime.TryParse, DateTime.Today, DateTime.DaysInMonth";

    /// <summary>запуск</summary>
    public void Run()
    {
        Console.Write("введи дату рождения (например, 15.05.2005): ");
        string input = Console.ReadLine() ?? "";

        if (!DateTime.TryParse(input, out DateTime birthDate))
        {
            Console.WriteLine("ошибка: некорректная дата");
            return;
        }

        DateTime today = DateTime.Today;
        if (birthDate.Date > today)
        {
            Console.WriteLine("ошибка: дата рождения не может быть в будущем");
            return;
        }

        int years = today.Year - birthDate.Year;
        int months = today.Month - birthDate.Month;
        int days = today.Day - birthDate.Day;

        if (days < 0)
        {
            months--;
            DateTime prevMonth = today.AddMonths(-1);
            days += DateTime.DaysInMonth(prevMonth.Year, prevMonth.Month);
        }

        if (months < 0)
        {
            years--;
            months += 12;
        }

        Console.WriteLine($"возраст: {years} лдет, {months} месяцев, {days} дней");
    }
}
