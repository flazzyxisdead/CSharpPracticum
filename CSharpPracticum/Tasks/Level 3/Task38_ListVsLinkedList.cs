using System.Diagnostics;

using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 38: List vs LinkedList (бенчмарк вставки в середину)
/// </summary>
public class Task38_ListVsLinkedList : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "List<T> vs LinkedList<T> (бенчмарк)";

    /// <summary>Описание задания</summary>
    public string Description => "Сравнить время вставки 1000 элементов в середину List<int> и LinkedList<int> размером 100 000.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Создать List<int> и LinkedList<int> по 100 000 элементов",
        "Вставить 1000 элементов в середину каждой коллекции",
        "Замерить время через Stopwatch, вывести и объяснить результат в комментарии"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "List<T>.Insert, LinkedList<T>.AddAfter, LinkedListNode<T>, Stopwatch";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        const int initialSize = 100000;
        const int insertCount = 1000;

        List<int> list = new List<int>(initialSize);
        LinkedList<int> linkedList = new LinkedList<int>();

        for (int i = 0; i < initialSize; i++)
        {
            list.Add(i);
            linkedList.AddLast(i);
        }

        Stopwatch sw = new Stopwatch();

        // 1. Вставка в середину List<int>
        // List построен на обычном массиве: при каждой вставке в середину приходится сдвигать
        // 50 000 элементов вправо, поэтому множественные вставки работают медленно.
        sw.Start();
        int midIndex = list.Count / 2;
        for (int i = 0; i < insertCount; i++)
        {
            list.Insert(midIndex, i);
        }
        sw.Stop();
        long listTime = sw.ElapsedMilliseconds;

        // 2. Вставка в середину LinkedList<int>
        // В двусвязном списке поиск середины по шагам занимает время (нет доступа по индексу),
        // но сама вставка 1000 узлов после найденного узла (AddAfter) происходит мгновенно (O(1))
        // простой перепривязкой ссылок без сдвига остальных элементов.
        sw.Restart();
        LinkedListNode<int>? middleNode = linkedList.First;
        for (int i = 0; i < initialSize / 2; i++)
        {
            middleNode = middleNode?.Next;
        }
        for (int i = 0; i < insertCount; i++)
        {
            if (middleNode != null)
            {
                middleNode = linkedList.AddAfter(middleNode, i);
            }
        }
        sw.Stop();
        long linkedListTime = sw.ElapsedMilliseconds;

        Console.WriteLine($"List<int>.Insert (1000 раз в середину):       {listTime} мс");
        Console.WriteLine($"LinkedList<int>.AddAfter (1000 раз в середину): {linkedListTime} мс");
        Console.WriteLine("Вывод: LinkedList быстрее при массовой вставке в найденное место, но медленнее при поиске по индексу.");
    }
}
