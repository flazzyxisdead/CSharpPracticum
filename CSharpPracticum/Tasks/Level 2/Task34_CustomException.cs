using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Пользовательское исключение при нехватке средств на счёте
/// </summary>
public class InsufficientFundsException : Exception
{
    /// <summary>Текущий баланс счёта</summary>
    public decimal Balance { get; }

    /// <summary>Запрошенная сумма снятия</summary>
    public decimal RequestedAmount { get; }

    /// <summary>Конструктор исключения</summary>
    public InsufficientFundsException(decimal balance, decimal requestedAmount)
        : base($"Недостаточно средств! Баланс: {balance} руб., запрошено: {requestedAmount} руб.")
    {
        Balance = balance;
        RequestedAmount = requestedAmount;
    }
}

/// <summary>
/// Простой банковский счёт
/// </summary>
public class BankAccount
{
    /// <summary>Текущий баланс</summary>
    public decimal Balance { get; private set; }

    /// <summary>Конструктор с начальным балансом</summary>
    public BankAccount(decimal initialBalance)
    {
        Balance = initialBalance;
    }

    /// <summary>Снятие средств со счёта</summary>
    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Сумма снятия должна быть больше нуля.");
        }
        if (amount > Balance)
        {
            throw new InsufficientFundsException(Balance, amount);
        }

        Balance -= amount;
        Console.WriteLine($"Успешно снято {amount} руб. Остаток: {Balance} руб.");
    }
}

/// <summary>
/// Задание 34: Пользовательские исключения и try/catch/finally
/// </summary>
public class Task34_CustomException : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "Свои исключения + try/catch/finally";

    /// <summary>Описание задания</summary>
    public string Description => "Реализовать исключение InsufficientFundsException и обработать снятие средств через try/catch/finally.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Класс InsufficientFundsException : Exception со свойствами Balance и RequestedAmount",
        "Метод Withdraw(decimal amount) в классе BankAccount",
        "Продемонстрировать try / catch / finally при успешном и неуспешном снятии"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "Наследование от Exception, throw new, try / catch / finally";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        BankAccount account = new BankAccount(1000m);
        Console.WriteLine($"Открыт счёт. Начальный баланс: {account.Balance} руб.\n");

        // Попытка 1: успешное снятие
        ProcessWithdraw(account, 400m);

        // Попытка 2: нехватка средств
        ProcessWithdraw(account, 800m);
    }

    private void ProcessWithdraw(BankAccount account, decimal amount)
    {
        Console.WriteLine($"Попытка снять {amount} руб.:");
        try
        {
            account.Withdraw(amount);
        }
        catch (InsufficientFundsException ex)
        {
            Console.WriteLine($"  [Ошибка операции] {ex.Message}");
        }
        finally
        {
            Console.WriteLine($"  [Finally] Транзакция завершена. Текущий баланс: {account.Balance} руб.\n");
        }
    }
}
