using RabbitMQ.Client;
using System.Text;

var rabbitHost = Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? "localhost";
Console.WriteLine($"=== ВНИМАНИЕ! ХОСТ ИЗ ПЕРЕМЕННОЙ: {rabbitHost} ===");
var factory = new ConnectionFactory()
{
    HostName = rabbitHost,
    UserName = "guest",
    Password = "guest",
    Port = 5672,
    VirtualHost = "/"
};
factory.AutomaticRecoveryEnabled = true; // Reconnects automatically
factory.TopologyRecoveryEnabled = true;   // Re-declares queues, exchanges, and bindings
IConnection connection = null;

// Пытаемся подключиться 10 раз с паузой в 4 секунды
for (int i = 1; i <= 10; i++)
{
    try
    {
        Console.WriteLine($"Попытка асинхронного подключения {i} из 10...");

        // Асинхронно создаем подключение
        connection = await factory.CreateConnectionAsync();
        Console.WriteLine("Подключение к RabbitMQ выполнено");
        break; // Успех, выходим из цикла
    }
    catch (Exception ex)
    {
        Console.WriteLine($"RabbitMQ еще недоступен. Ждем... (Ошибка: {ex.Message})");
        await Task.Delay(4000); // Асинхронная задержка вместо Thread.Sleep
    }
}

await using (connection)
{
    using (IChannel channel = await connection.CreateChannelAsync()) 
    {
        // 1. Declare the durable queue (Создаем очеред в Rabbit)
        // durable: true гарантирует сохранение очереди после перезапуска брокера
        // exclusive: false позволяет использовать очередь другим соединениям
        // autoDelete: false сохраняет очередь даже после отключения последнего потребителя
        await channel.QueueDeclareAsync(queue: "first",
            exclusive: false,
            durable: true,
            autoDelete: false,
            arguments: null);
        int i = 0;
        while (true) 
        {
            string message = $"Привет, RabbitMQ!!! это сообщение № {++i}";
            var myBodyMessage = Encoding.UTF8.GetBytes(message);
            await channel.BasicPublishAsync(exchange: "",
                routingKey: "first", // Имя очереди выступает routing key при пустом exchange
                body: myBodyMessage);
            await Task.Delay(15000);
        }
    }
}
