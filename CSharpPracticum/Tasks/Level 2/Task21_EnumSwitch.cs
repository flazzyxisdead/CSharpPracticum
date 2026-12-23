using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// ппречисление статусов заказа
/// </summary>
public enum OrderStatus
{
    /// <summary>новый заказ</summary>
    New,
    /// <summary>в обработке</summary>
    Processing,
    /// <summary>отравлен</summary>
    Shipped,
    /// <summary>доставлен</summary>
    Delivered,
    /// <summary>отменён</summary>
    Cancelled
}

/// <summary>
/// 21 заданка - enum и switch
/// </summary>
public class Task21_EnumSwitch : ITask
{
    public string Title => "Enum + switch (статусы заказа)";

    public string Description => "создать перечисление OrderStatus и вывести описание и допустимые переходы для статуса";

    /// <summary>ьтребования</summary>
    public string[] Requirements => new[]
    {
        "создать enum OrderStatus (New, Processing, Shipped, Delivered, Cancelled)",
        "реализовать метод получения описания и допустимых следующих статусов через switch",
        "проверить ввод через Enum.TryParse (без учёта регистра)"
    };

    /// <summary>подсказка</summary>
    public string Hint => "enum, Enum.TryParse(..., true, out ...), switch";

    /// <summary>Запуск</summary>
    public void Run()
    {
        Console.WriteLine("доступные статусы: New, Processing, Shipped, Delivered, Cancelled");
        Console.Write("введи статус заказа: ");
        string input = Console.ReadLine()?.Trim() ?? "";

        if (Enum.TryParse<OrderStatus>(input, true, out OrderStatus status) && Enum.IsDefined(typeof(OrderStatus), status))
        {
            PrintStatusInfo(status);
        }
        else
        {
            Console.WriteLine("ошибка: неизвестный статус заказа");
        }
    }

    private void PrintStatusInfo(OrderStatus status)
    {
        switch (status)
        {
            case OrderStatus.New:
                Console.WriteLine("описание: заказ создан и ожидает обработки");
                Console.WriteLine("следующие статусы: Processing, Cancelled");
                break;
            case OrderStatus.Processing:
                Console.WriteLine("описание: заказ собирается на складе");
                Console.WriteLine("следующие статусы: Shipped, Cancelled");
                break;
            case OrderStatus.Shipped:
                Console.WriteLine("описание: заказ передан в доставку");
                Console.WriteLine("следующие статусы: Delivered");
                break;
            case OrderStatus.Delivered:
                Console.WriteLine("описание: заказ успешно вручён клиенту");
                Console.WriteLine("следующие статусы: нет (конечный статус)");
                break;
            case OrderStatus.Cancelled:
                Console.WriteLine("описание: заказ отменён");
                Console.WriteLine("следующие статусы: нет (конечный статус)");
                break;
        }
    }
}
