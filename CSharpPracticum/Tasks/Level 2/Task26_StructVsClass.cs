using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Интерфейс стратегии расчёта скидки
/// </summary>
public interface IDiscountStrategy
{
    /// <summary>Применить скидку к цене</summary>
    decimal Apply(decimal price);
}

/// <summary>Без скидки (0%)</summary>
public class NoDiscount : IDiscountStrategy
{
    /// <summary>Возвращает цену без изменений</summary>
    public decimal Apply(decimal price) => price;
}

/// <summary>VIP-скидка (10%)</summary>
public class VipDiscount : IDiscountStrategy
{
    /// <summary>Уменьшает цену на 10%</summary>
    public decimal Apply(decimal price) => price * 0.90m;
}

/// <summary>Промо-скидка (20%)</summary>
public class PromoDiscount : IDiscountStrategy
{
    /// <summary>Уменьшает цену на 20%</summary>
    public decimal Apply(decimal price) => price * 0.80m;
}

/// <summary>
/// Калькулятор цены, использующий выбранную стратегию
/// </summary>
public class PriceCalculator
{
    private readonly IDiscountStrategy _strategy;

    /// <summary>Конструктор с передачей стратегии</summary>
    public PriceCalculator(IDiscountStrategy strategy)
    {
        _strategy = strategy;
    }

    /// <summary>Расчёт итоговой цены</summary>
    public decimal Calculate(decimal basePrice)
    {
        return _strategy.Apply(basePrice);
    }
}

/// <summary>
/// Задание 26: Паттерн «Стратегия» (скидки)
/// </summary>
public class Task26_StructVsClass : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "Паттерн «Стратегия» (скидки)";

    /// <summary>Описание задания</summary>
    public string Description => "Реализовать калькулятор скидок через паттерн «Стратегия» (NoDiscount, VipDiscount 10%, PromoDiscount 20%).";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Интерфейс IDiscountStrategy с методом Apply(decimal price)",
        "Реализации: NoDiscount, VipDiscount (10%), PromoDiscount (20%)",
        "Класс PriceCalculator, принимающий стратегию в конструкторе",
        "Продемонстрировать расчёт цены с каждой стратегией"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "interface IDiscountStrategy, композиция в PriceCalculator";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        decimal price = 1000m;
        Console.WriteLine($"Базовая цена товара: {price} руб.\n");

        PriceCalculator calcNo = new PriceCalculator(new NoDiscount());
        Console.WriteLine($"NoDiscount (0%):    {calcNo.Calculate(price)} руб.");

        PriceCalculator calcVip = new PriceCalculator(new VipDiscount());
        Console.WriteLine($"VipDiscount (10%):  {calcVip.Calculate(price)} руб.");

        PriceCalculator calcPromo = new PriceCalculator(new PromoDiscount());
        Console.WriteLine($"PromoDiscount (20%): {calcPromo.Calculate(price)} руб.");
    }
}
