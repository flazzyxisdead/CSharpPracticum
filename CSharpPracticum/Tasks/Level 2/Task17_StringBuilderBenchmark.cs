using System.Diagnostics;
using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public class Task17_StringBuilderBenchmark : ITask
{
    public string Title => "StringBuilder vs конкатенация (замер)";

    public string Description => "сравнить скорость сборки строки из 50 000 чисел через + и StringBuilder";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "собрать строку из 10 000 (или 100 000) чисел двумя способами",
        "замерить время каждого через Stopwatch, вывести оба времени и разницу",
        "объяснить в комментарии, почему StringBuilder быстрее"
    };

    /// <summary>подсказка</summary>
    public string Hint => "System.Text.StringBuilder, System.Diagnostics.Stopwatch";

    /// <summary>запуск/summary>
    public void Run()
    {
        int count = 50000;
        Stopwatch sw = new Stopwatch();

        // 1. обычная конкатенация через +
        // строки стринг в шарпе неизменяемы, при каждом += в памяти создаётся новая строка
        // старая копируется, это тратит много времени и памяти
        sw.Start();
        string strResult = "";
        for (int i = 0; i < count; i++)
        {
            strResult += i.ToString();
        }
        sw.Stop();
        long concatTime = sw.ElapsedMilliseconds;

        // 2. сборка через StringBuilder
        // оно использует внутренний меняющийся буфер символов и не клипает новый объект на каждом муве
        sw.Restart();
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < count; i++)
        {
            sb.Append(i);
        }
        string sbResult = sb.ToString();
        sw.Stop();
        long sbTime = sw.ElapsedMilliseconds;

        Console.WriteLine($"строки идентичны: {strResult == sbResult}");
        Console.WriteLine($"конкатенация (+): {concatTime} мс");
        Console.WriteLine($"StringBuilder:    {sbTime} мс");
        Console.WriteLine($"разница:          {concatTime - sbTime} мс");
    }
}
