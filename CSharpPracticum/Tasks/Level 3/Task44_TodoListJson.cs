using System.Text.Json;

using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Модель задачи Todo List
/// </summary>
public class TaskItem
{
    /// <summary>Уникальный номер</summary>
    public int Id { get; set; }

    /// <summary>Текст задачи</summary>
    public string Title { get; set; } = "";

    /// <summary>Статус выполнения</summary>
    public bool IsDone { get; set; }
}

/// <summary>
/// Репозиторий для хранения задач в JSON-файле (CRUD)
/// </summary>
public class TaskRepository
{
    private readonly string _filePath = "tasks.json";
    private List<TaskItem> _items;

    /// <summary>Конструктор с загрузкой данных из файла</summary>
    public TaskRepository()
    {
        _items = LoadFromFile();
    }

    /// <summary>Получить все задачи</summary>
    public List<TaskItem> GetAll() => _items;

    /// <summary>Добавить новую задачу</summary>
    public void Add(TaskItem item)
    {
        _items.Add(item);
        SaveToFile();
    }

    /// <summary>Найти задачу по Id</summary>
    public TaskItem? GetById(int id) => _items.FirstOrDefault(x => x.Id == id);

    /// <summary>Сохранить изменения после обновления</summary>
    public void Update() => SaveToFile();

    /// <summary>Удалить задачу</summary>
    public bool Delete(int id)
    {
        TaskItem? item = GetById(id);
        if (item == null) return false;

        _items.Remove(item);
        SaveToFile();
        return true;
    }

    private List<TaskItem> LoadFromFile()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                return new List<TaskItem>();
            }
            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
        }
        catch
        {
            Console.WriteLine("Предупреждение: не удалось прочитать tasks.json, создан новый список.");
            return new List<TaskItem>();
        }
    }

    private void SaveToFile()
    {
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        string json = JsonSerializer.Serialize(_items, options);
        File.WriteAllText(_filePath, json);
    }
}

/// <summary>
/// Сервис бизнес-логики для Todo List
/// </summary>
public class TaskService
{
    private readonly TaskRepository _repo;

    /// <summary>Конструктор сервиса</summary>
    public TaskService(TaskRepository repo)
    {
        _repo = repo;
    }

    /// <summary>Создать задачу с автогенерацией Id</summary>
    public void CreateTask(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Ошибка: название задачи не может быть пустым.");
            return;
        }

        List<TaskItem> all = _repo.GetAll();
        int nextId = all.Count == 0 ? 1 : all.Max(x => x.Id) + 1;

        _repo.Add(new TaskItem { Id = nextId, Title = title.Trim(), IsDone = false });
        Console.WriteLine($"Задача #{nextId} добавлена.");
    }

    /// <summary>Показать все задачи</summary>
    public void ShowAll()
    {
        List<TaskItem> all = _repo.GetAll();
        if (all.Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        foreach (TaskItem t in all)
        {
            string status = t.IsDone ? "[X]" : "[ ]";
            Console.WriteLine($"{t.Id}. {status} {t.Title}");
        }
    }

    /// <summary>Отметить задачу выполненной</summary>
    public void MarkAsDone(int id)
    {
        TaskItem? item = _repo.GetById(id);
        if (item == null)
        {
            Console.WriteLine($"Ошибка: задача с Id = {id} не найдена.");
            return;
        }

        item.IsDone = true;
        _repo.Update();
        Console.WriteLine($"Задача #{id} отмечена выполненной.");
    }

    /// <summary>Удалить задачу по Id</summary>
    public void RemoveTask(int id)
    {
        if (_repo.Delete(id))
            Console.WriteLine($"Задача #{id} удалена.");
        else
            Console.WriteLine($"Ошибка: задача с Id = {id} не найдена.");
    }
}

/// <summary>
/// Задание 44: Мини-проект «Todo List» (классы + JSON)
/// </summary>
public class Task44_TodoListJson : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "Мини-проект «Todo List» (классы + JSON)";

    /// <summary>Описание задания</summary>
    public string Description => "Консольный менеджер задач с сохранением в tasks.json и слоями Item / Repository / Service.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Классы: TaskItem (Id, Title, IsDone), TaskRepository (CRUD), TaskService",
        "Операции: добавить, вывести все, отметить выполненной, удалить",
        "Сохранение/загрузка через System.Text.Json (файл tasks.json)",
        "Меню действий и обработка ошибок"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "System.Text.Json.JsonSerializer, File.ReadAllText / WriteAllText";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        TaskRepository repo = new TaskRepository();
        TaskService service = new TaskService(repo);

        while (true)
        {
            Console.WriteLine("\n--- Todo List (tasks.json) ---");
            Console.WriteLine("1. Показать все задачи");
            Console.WriteLine("2. Добавить задачу");
            Console.WriteLine("3. Отметить выполненной");
            Console.WriteLine("4. Удалить задачу");
            Console.WriteLine("0. Выход из Todo List");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine()?.Trim() ?? "";
            switch (choice)
            {
                case "1":
                    service.ShowAll();
                    break;
                case "2":
                    Console.Write("Введите название задачи: ");
                    string title = Console.ReadLine() ?? "";
                    service.CreateTask(title);
                    break;
                case "3":
                    int doneId = ConsoleHelper.ReadInt("Введите Id задачи: ");
                    service.MarkAsDone(doneId);
                    break;
                case "4":
                    int delId = ConsoleHelper.ReadInt("Введите Id задачи для удаления: ");
                    service.RemoveTask(delId);
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неизвестная команда.");
                    break;
            }
        }
    }
}
