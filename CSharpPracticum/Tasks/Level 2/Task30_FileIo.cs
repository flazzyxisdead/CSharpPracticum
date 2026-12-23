using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Исключение при недостатке средств на счёте
/// </summary>
public class InsufficientFundsException : Exception
{
    /// <summary>Конструктор с текстом ошибки</summary>
    public InsufficientFundsException(string message) : base(message) { }
}

/// <summary>
/// Банковский счёт с пополнением и снятием
/// </summary>
public class BankAccount
{
    private decimal _balance;

    /// <summary>Текущий баланс (только для чтения)</summary>
    public decimal Balance => _balance;

    /// <summary>Конструктор с начальным балансом</summary>
    public BankAccount(decimal initialBalance = 0)
    {
        _balance = initialBalance;
    }

    /// <summary>Пополнение счёта</summary>
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма пополнения должна быть больше 0.");
            return;
        }
        _balance += amount;
        Console.WriteLine($"Пополнение на {amount} руб. Текущий баланс: {_balance} руб.");
    }

    /// <summary>Снятие средств со счёта</summary>
    public void Withdraw(decimal amount)
    {
        if (amount > _balance)
        {
            throw new InsufficientFundsException($"Недостаточно средств! Баланс: {_balance} руб., попытка снять: {amount} руб.");
        }
        _balance -= amount;
        Console.WriteLine($"Снятие {amount} руб. Остаток: {_balance} руб.");
    }
}

/// <summary>
/// Задание 30: BankAccount + свой Exception
/// </summary>
public class Task30_FileIo : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "BankAccount + свой Exception";

    /// <summary>Описание задания</summary>
    public string Description => "Реализовать банковский счёт (Deposit, Withdraw) с собственным исключением InsufficientFundsException.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Класс BankAccount с приватным балансом",
        "Методы Deposit(decimal) и Withdraw(decimal)",
        "Свой класс InsufficientFundsException : Exception",
        "Withdraw бросает исключение, если сумма больше баланса"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "class InsufficientFundsException : Exception, try / catch";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        BankAccount account = new BankAccount(500m);
        Console.WriteLine($"Счёт открыт. Начальный баланс: {account.Balance} руб.\n");

        account.Deposit(1000m);

        try
        {
            Console.WriteLine("\nПопытка снять 700 руб.:");
            account.Withdraw(700m);

            Console.WriteLine("\nПопытка снять 1200 руб. (больше остатка):");
            account.Withdraw(1200m);
        }
        catch (InsufficientFundsException ex)
        {
            Console.WriteLine($"[Исключение поймано]: {ex.Message}");
        }

        Console.WriteLine($"\nИтоговый баланс счёта: {account.Balance} руб.");
    }
}
