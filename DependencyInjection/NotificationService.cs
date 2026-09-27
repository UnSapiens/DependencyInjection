using Microsoft.Extensions.DependencyInjection;

public class NotificationService
{
    private readonly IEnumerable<IMessageService> _messageServices;

    public NotificationService(IEnumerable<IMessageService> messageServices)
    {
        _messageServices = messageServices;
        Console.WriteLine("Конструктор - " + GetType().Name);
    }
        
    public void Notify()
	{
        foreach (var service in _messageServices)
        {
            service?.SendMessage("Сообщение при Notify");
	    }
    }

    public void NotifyAll()
    {
        foreach (var service in _messageServices)
        {
            service?.SendMessage("Сообщение при NotifyAll");
        }
    }
}
public interface IMessageService
{
    void SendMessage(string Message);
}

class EmailService : IMessageService
{
    private readonly ILogger _logger;
    private readonly IDatabase _database;
    public EmailService(ILogger logger, IDatabase database)
    {
        _logger = logger;
        _database = database;
        Console.WriteLine("Конструктор - " + GetType().Name);
    }
    public void SendMessage(string message)
    {
        Console.WriteLine("EMail message - " + message);
        _database.Save();
        _logger.Log("EMail сообщение успешно отправлено");
    }
}

public class TelegramService : IMessageService
{
    private readonly ILogger _logger;
    public TelegramService(ILogger logger)
    {
        _logger = logger;
        Console.WriteLine("Конструктор - " + GetType().Name);
    }
    
    public void SendMessage(string message)
    {
        Console.WriteLine("Telegram message - " + message);
        _logger.Log("Telegramm сообщение успешно отправлено");
    }
}