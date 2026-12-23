using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Типы уведомлений
/// </summary>
public enum NotificationType
{
    /// <summary>Электронная почта</summary>
    Email,
    /// <summary>СМС-сообщение</summary>
    Sms,
    /// <summary>Push-уведомление</summary>
    Push
}

/// <summary>
/// Интерфейс уведомления
/// </summary>
public interface INotification
{
    /// <summary>Отправить сообщение</summary>
    void Send(string message);
}

/// <summary>Отправка по Email</summary>
public class EmailNotification : INotification
{
    /// <summary>Отправка Email</summary>
    public void Send(string message) => Console.WriteLine($"[Email] Отправлено письмо: {message}");
}

/// <summary>Отправка по SMS</summary>
public class SmsNotification : INotification
{
    /// <summary>Отправка SMS</summary>
    public void Send(string message) => Console.WriteLine($"[SMS] Отправлено сообщение: {message}");
}

/// <summary>Отправка Push</summary>
public class PushNotification : INotification
{
    /// <summary>Отправка Push</summary>
    public void Send(string message) => Console.WriteLine($"[Push] Всплывающее уведомление: {message}");
}

/// <summary>
/// Фабрика создания уведомлений
/// </summary>
public static class NotificationFactory
{
    /// <summary>Создаёт нужный объект уведомления по типу</summary>
    public static INotification Create(NotificationType type)
    {
        switch (type)
        {
            case NotificationType.Email:
                return new EmailNotification();
            case NotificationType.Sms:
                return new SmsNotification();
            case NotificationType.Push:
                return new PushNotification();
            default:
                throw new ArgumentException("Неизвестный тип уведомления");
        }
    }
}

/// <summary>
/// Задание 29: Паттерн «Фабрика» (уведомления)
/// </summary>
public class Task29_DelegatesEvents : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "Паттерн «Фабрика» (уведомления)";

    /// <summary>Описание задания</summary>
    public string Description => "Реализовать NotificationFactory.Create(NotificationType) для Email, Sms и Push уведомлений.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Интерфейс INotification с методом Send(string message)",
        "Реализации: EmailNotification, SmsNotification, PushNotification",
        "NotificationFactory.Create(NotificationType type) возвращает нужную реализацию",
        "enum NotificationType { Email, Sms, Push }"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "interface INotification, static class NotificationFactory, switch";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        INotification email = NotificationFactory.Create(NotificationType.Email);
        INotification sms = NotificationFactory.Create(NotificationType.Sms);
        INotification push = NotificationFactory.Create(NotificationType.Push);

        email.Send("Ваш заказ №104 подтверждён.");
        sms.Send("Код подтверждения: 4819");
        push.Send("У вас новое сообщение!");
    }
}
