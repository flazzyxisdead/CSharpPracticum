using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// абстрактный класс животного
/// </summary>
public abstract class Animal
{
    /// <summary>кличка</summary>
    public string Name { get; set; }

    /// <summary>конструктор</summary>
    protected Animal(string name)
    {
        Name = name;
    }

    /// <summary>издать звук</summary>
    public abstract string MakeSound();

    /// <summary>инфа</summary>
    public virtual void PrintInfo()
    {
        Console.WriteLine($"{GetType().Name} по кличке {Name} говорит: {MakeSound()}");
    }
}

/// <summary>шабака</summary>
public class Dog : Animal
{
    /// <summary>конструктор шабаки</summary>
    public Dog(string name) : base(name) { }

    /// <summary>хав хав шабаки</summary>
    public override string MakeSound() => "гав гав!";
}

/// <summary>кiшка</summary>
public class Cat : Animal
{
    /// <summary>конструктор кiшки</summary>
    public Cat(string name) : base(name) { }

    /// <summary>мяуканье кiшки</summary>
    public override string MakeSound() => "мяу!";
}

/// <summary>корова</summary>
public class Cow : Animal
{
    /// <summary>конструктор коровы</summary>
    public Cow(string name) : base(name) { }

    /// <summary>мычание коровы</summary>
    public override string MakeSound() => "Мууу!";
}

/// <summary>
/// 24 заданка ООП (наследование и полиморфизм)
/// </summary>
public class Task24_AnimalsOop : ITask
{
    public string Title => "ООП: иерархия животных (полиморфизм)";

    public string Description => "создать базовый класс Animal и наследников Dog, Cat, Cow; вызвать методы через коллекцию базового типа";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "абстрактный класс Animal с виртуальными/абстрактными методами",
        "минимум 3 наследника: Dog, Cat, Cow",
        "собрать в List<Animal> и вызвать методы в цикле (полиморфизм)"
    };

    /// <summary>подсказка</summary>
    public string Hint => "abstract, virtual, override, List<Animal>";

    /// <summary>запуск</summary>
    public void Run()
    {
        List<Animal> animals = new List<Animal>
        {
            new Dog("шарик"),
            new Cat("жмурка"),
            new Cow("бурёнка"),
            new Dog("рекс")
        };

        foreach (Animal animal in animals)
        {
            animal.PrintInfo();
        }
    }
}
