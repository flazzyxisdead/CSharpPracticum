using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Базовый абстрактный класс животного
/// </summary>
public abstract class Animal
{
    /// <summary>Кличка животного</summary>
    public string Name { get; set; }

    /// <summary>Конструктор животного</summary>
    protected Animal(string name)
    {
        Name = name;
    }

    /// <summary>Издать звук</summary>
    public abstract string MakeSound();

    /// <summary>Строковое представление животного</summary>
    public override string ToString()
    {
        return $"{GetType().Name} по имени {Name}";
    }
}

/// <summary>Собака</summary>
public class Dog : Animal
{
    /// <summary>Конструктор собаки</summary>
    public Dog(string name) : base(name) { }

    /// <summary>Звук собаки</summary>
    public override string MakeSound() => "Гав-гав!";
}

/// <summary>Кошка</summary>
public class Cat : Animal
{
    /// <summary>Конструктор кошки</summary>
    public Cat(string name) : base(name) { }

    /// <summary>Звук кошки</summary>
    public override string MakeSound() => "Мяу!";
}

/// <summary>Птица</summary>
public class Bird : Animal
{
    /// <summary>Конструктор птицы</summary>
    public Bird(string name) : base(name) { }

    /// <summary>Звук птицы</summary>
    public override string MakeSound() => "Чирик-чирик!";

    /// <summary>Полёт птицы</summary>
    public void Fly()
    {
        Console.WriteLine($"  -> {Name} взлетает в небо!");
    }
}

/// <summary>
/// Задание 24: ООП: Animal -> Dog/Cat/Bird
/// </summary>
public class Task24_AnimalsOop : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "ООП: Animal -> Dog/Cat/Bird";

    /// <summary>Описание задания</summary>
    public string Description => "Построить иерархию животных с абстрактным классом Animal и наследниками Dog, Cat, Bird.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Абстрактный класс Animal: свойство Name, абстрактный MakeSound(), переопределённый ToString()",
        "Классы Dog, Cat, Bird — наследники, реализуют MakeSound()",
        "Bird дополнительно имеет метод Fly()",
        "Продемонстрировать полиморфизм в цикле по List<Animal>"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "abstract, override, ToString(), List<Animal>";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        List<Animal> animals = new List<Animal>
        {
            new Dog("Бобик"),
            new Cat("Барсик"),
            new Bird("Кеша")
        };

        foreach (Animal animal in animals)
        {
            Console.WriteLine($"{animal} говорит: {animal.MakeSound()}");
            if (animal is Bird bird)
            {
                bird.Fly();
            }
        }
    }
}
