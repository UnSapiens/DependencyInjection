using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Xml.Schema;

class Program
{
    static async Task Main(string[] args)
    {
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
                await Task.Delay(4000); 
            }
        }

        await using (connection) { 
            using IChannel channel = await connection.CreateChannelAsync();
            
            // 1. Declare the durable queue (Создаем очеред в Rabbit)
            // durable: true гарантирует сохранение очереди после перезапуска брокера
            // exclusive: false позволяет использовать очередь другим соединениям
            // autoDelete: false сохраняет очередь даже после отключения последнего потребителя
            string queueName = "first";
            await channel.QueueDeclareAsync(queue: "first",
                exclusive: false,
                durable: true,
                autoDelete: false,
                arguments: null);
            // Настраиваем получение по одному сообщению за раз
            await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false);
        
            // Создаем асинхронного потребителя
            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.ReceivedAsync += async (model, es) =>
            {
                try
                {
                    var body = es.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    // Имитация полезной работы
                    await Task.Delay(1000);

                    // Ручное подтверждение успешной обработки (ACK) // НЕ требуется.
                    //await channel.BasicAckAsync(deliveryTag: es.DeliveryTag, multiple: false);
                    Console.WriteLine(message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Ошибка] {ex.Message}");
                    // При сбое возвращаем сообщение в очередь (NACK)
                    await channel.BasicNackAsync(deliveryTag: es.DeliveryTag, multiple: false, requeue: true);
                }
            };

            await channel.BasicConsumeAsync(
                queue: queueName,
                autoAck: true,
                consumer: consumer
            );

            Console.WriteLine("[*] Слушатель запущен. Ожидание сообщений. Нажмите Ctrl+C для выхода.");
            // Защита от завершения метода Main — держим процесс бесконечно живым
            var tcs = new TaskCompletionSource();
            using var cts = new CancellationTokenSource();
            Console.CancelKeyPress += (sender, e) =>
            {
                e.Cancel = true;
                tcs.SetResult();
            };

            await tcs.Task;
        }
    }
}