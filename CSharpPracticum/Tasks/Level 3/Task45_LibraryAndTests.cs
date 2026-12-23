using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Модель книги в библиотеке
/// </summary>
public class Book
{
    /// <summary>Название книги</summary>
    public string Title { get; set; }

    /// <summary>Автор книги</summary>
    public string Author { get; set; }

    /// <summary>Доступна ли книга для выдачи</summary>
    public bool IsAvailable { get; set; } = true;

    /// <summary>Конструктор книги</summary>
    public Book(string title, string author)
    {
        Title = title;
        Author = author;
    }
}

/// <summary>
/// Модель читателя библиотеки
/// </summary>
public class Reader
{
    /// <summary>Имя читателя</summary>
    public string Name { get; set; }

    /// <summary>Список книг на руках</summary>
    public List<Book> BorrowedBooks { get; } = new List<Book>();

    /// <summary>Конструктор читателя</summary>
    public Reader(string name)
    {
        Name = name;
    }
}

/// <summary>
/// Логика работы библиотеки (выдача и возврат книг)
/// </summary>
public class Library
{
    /// <summary>Максимальный лимит книг на одного читателя</summary>
    public const int MaxBooksPerReader = 3;

    /// <summary>Выдать книгу читателю</summary>
    public void BorrowBook(Reader reader, Book book)
    {
        if (!book.IsAvailable)
        {
            throw new InvalidOperationException($"Книга «{book.Title}» уже выдана другому читателю!");
        }

        if (reader.BorrowedBooks.Count >= MaxBooksPerReader)
        {
            throw new InvalidOperationException($"Читатель {reader.Name} достиг лимита ({MaxBooksPerReader} книги)!");
        }

        book.IsAvailable = false;
        reader.BorrowedBooks.Add(book);
    }

    /// <summary>Вернуть книгу в библиотеку</summary>
    public void ReturnBook(Reader reader, Book book)
    {
        if (!reader.BorrowedBooks.Contains(book))
        {
            throw new InvalidOperationException($"У читателя {reader.Name} нет книги «{book.Title}»!");
        }

        reader.BorrowedBooks.Remove(book);
        book.IsAvailable = true;
    }
}

/// <summary>
/// Задание 45: Мини-проект «Библиотека» + юнит-тесты
/// </summary>
public class Task45_LibraryAndTests : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "Мини-проект «Библиотека» + юнит-тесты";

    /// <summary>Описание задания</summary>
    public string Description => "Реализовать классы Book, Reader, Library с лимитом 3 книги и покрыть 5+ тестами xUnit.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Классы: Book (Title, Author, IsAvailable), Reader (Name, BorrowedBooks), Library",
        "Выдача книги, возврат, лимит не больше 3 книг на читателя",
        "Исключения при повторной выдаче книги и превышении лимита",
        "5+ юнит-тестов (xUnit) на ключевые сценарии"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "xUnit [Fact], Assert.Throws<InvalidOperationException>, dotnet test";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        Library library = new Library();
        Reader reader = new Reader("Алексей");
        Book b1 = new Book("Война и мир", "Л. Толстой");
        Book b2 = new Book("Преступление и наказание", "Ф. Достоевский");

        library.BorrowBook(reader, b1);
        library.BorrowBook(reader, b2);
        Console.WriteLine($"Читатель {reader.Name} взял книги. На руках: {reader.BorrowedBooks.Count} шт.");

        library.ReturnBook(reader, b1);
        Console.WriteLine($"Вернул «{b1.Title}». Доступна: {b1.IsAvailable}. На руках: {reader.BorrowedBooks.Count} шт.");
        Console.WriteLine("\nЮнит-тесты (6 шт.) находятся в проекте CSharpPracticum.Tests (запуск: dotnet test).");
    }
}
