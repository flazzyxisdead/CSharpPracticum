using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// модель товара для LINQ-запросов
/// </summary>
public class ProductItem
{
    /// <summary>название</summary>
    public string Name { get; set; } = "";

    /// <summary>категория</summary>
    public string Category { get; set; } = "";

    /// <summary>цена</summary>
    public decimal Price { get; set; }

    /// <summary>кол-во на складе</summary>
    public int Stock { get; set; }
}

/// <summary>
/// Заданка 28 коллекция объектов + 10 LINQ-запросов
/// </summary>
public class Task28_LinqQueries : ITask
{
    public string Title => "коллекция объектов + 10 LINQ-запросов";

    public string Description => "на коллекции из 15+ товаров выполнить 10 различных LINQ-запросов";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "коллекция минимум из 15 товаров разных категорий",
        "выполнить 10 запросов: Where, OrderBy, GroupBy, Select, FirstOrDefault, Any/All, Sum/Average, Skip/Take"
    };

    /// <summary>подсказка</summary>
    public string Hint => "System.Linq: Where, OrderByDescending, GroupBy, Select, FirstOrDefault, Any, All, Sum, Average, Skip, Take";

    /// <summary>зщапуск</summary>
    public void Run()
    {
        List<ProductItem> products = new List<ProductItem>
        {
            new ProductItem { Name = "ноутбук pro", Category = "электроника", Price = 85000, Stock = 5 },
            new ProductItem { Name = "мышь беспроводная", Category = "электроника", Price = 1500, Stock = 25 },
            new ProductItem { Name = "клавиатура механическая", Category = "электроника", Price = 6500, Stock = 12 },
            new ProductItem { Name = "монитор 27\"", Category = "электроника", Price = 24000, Stock = 0 },
            new ProductItem { Name = "наушники", Category = "электроника", Price = 4200, Stock = 15 },
            new ProductItem { Name = "стол офисный", Category = "мебель", Price = 12000, Stock = 4 },
            new ProductItem { Name = "кресло компьютерное", Category = "мебель", Price = 18500, Stock = 7 },
            new ProductItem { Name = "шкаф для документов", Category = "мебель", Price = 15000, Stock = 2 },
            new ProductItem { Name = "лампа настольная", Category = "мебель", Price = 2100, Stock = 18 },
            new ProductItem { Name = "тетрадь А4", Category = "канцелярия", Price = 150, Stock = 100 },
            new ProductItem { Name = "ручка гелевая", Category = "канцелярия", Price = 80, Stock = 200 },
            new ProductItem { Name = "блокнот", Category = "канцелярия", Price = 350, Stock = 45 },
            new ProductItem { Name = "папка-скоросшиватель", Category = "канцелярия", Price = 120, Stock = 0 },
            new ProductItem { Name = "кофе зерновой 1кг", Category = "продукты", Price = 1800, Stock = 14 },
            new ProductItem { Name = "чай зелёный", Category = "продукты", Price = 450, Stock = 30 }
        };

        // 1. Where: товары дороже 10 000
        var expensive = products.Where(p => p.Price > 10000).ToList();
        Console.WriteLine($"1. товары дороже 10 000 ({expensive.Count} шт.): " + string.Join(", ", expensive.Select(p => p.Name)));

        // 2. OrderByDescending: топ-3 самых дорогих
        var top3 = products.OrderByDescending(p => p.Price).Take(3);
        Console.WriteLine("2. топ-3 дорогих: " + string.Join(", ", top3.Select(p => $"{p.Name} ({p.Price})")));

        // 3. GroupBy: количество товаров по категориям
        Console.WriteLine("3. группировка по категориям:");
        foreach (var g in products.GroupBy(p => p.Category))
        {
            Console.WriteLine($"   - {g.Key}: {g.Count()} шт.");
        }

        // 4. Select: проекция названий в верхний регистр (первые 4)
        var upperNames = products.Select(p => p.Name.ToUpper()).Take(4);
        Console.WriteLine("4. проекция Select (первые 4): " + string.Join(", ", upperNames));

        // 5. FirstOrDefault: поиск товара которого нет на складе
        var outOfStock = products.FirstOrDefault(p => p.Stock == 0);
        Console.WriteLine($"5. первый товар с остатком 0: {outOfStock?.Name ?? "Не найдено"}");

        // 6. Any: есть ли товары дешевле 100 руб
        bool hasCheap = products.Any(p => p.Price < 100);
        Console.WriteLine($"6. есть товары дешевле 100 руб (Any): {hasCheap}");

        // 7. All: у всех ли товаров положительная цена
        bool allPositivePrice = products.All(p => p.Price > 0);
        Console.WriteLine($"7. у всех цена > 0 (All): {allPositivePrice}");

        // 8. Sum: общая стоимость всех остатков на складе
        decimal totalWarehouseValue = products.Sum(p => p.Price * p.Stock);
        Console.WriteLine($"8. общая стоимость склада (Sum): {totalWarehouseValue:N2} руб.");

        // 9. Average: средняя цена в категории электроника
        double avgElectronics = (double)products.Where(p => p.Category == "Электроника").Average(p => p.Price);
        Console.WriteLine($"9. средняя цена в Электронике (Average): {avgElectronics:F2} руб.");

        // 10. Skip + Take: пагинация (2-я страница по 3 товара после сортировки по имени)
        var page2 = products.OrderBy(p => p.Name).Skip(3).Take(3).Select(p => p.Name);
        Console.WriteLine("10. страница 2 (Skip 3, Take 3): " + string.Join(", ", page2));
    }
}
