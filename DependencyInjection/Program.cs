using Microsoft.Extensions.DependencyInjection;

namespace MyDependencyInjection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IServiceCollection services = new ServiceCollection();

            services.AddSingleton<IMessageService, EmailService>();
            services.AddSingleton<IMessageService, TelegramService>();
            //services.AddKeyedSingleton<IMessageService, EmailService>("Email");
            //services.AddKeyedSingleton<IMessageService, TelegramService>("Telegramm");
            services.AddSingleton<NotificationService>();
            services.AddSingleton<ILogger, ConsoleLogger>();
            services.AddSingleton<IDatabase, FireBirdDatabase>();

            var ServiceProvider = services.BuildServiceProvider();

            var notificationService = ServiceProvider.GetRequiredService<NotificationService>();
            var emailService = ServiceProvider.GetRequiredService<IMessageService>();
            var telegramService = ServiceProvider.GetRequiredService<IMessageService>();
            var fireBirdDatabase = ServiceProvider.GetRequiredService<IDatabase>();

            //emailService.SendMessage("WTF email");
            //telegramService.SendMessage("WTF telegramm");
            notificationService.Notify();

            Console.ReadLine();
        }
    }
}
