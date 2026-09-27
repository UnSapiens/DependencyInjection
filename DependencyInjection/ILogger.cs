public interface ILogger
{
    void Log(string message);
}
public class ConsoleLogger : ILogger
{
    public ConsoleLogger()
    {
        Console.WriteLine("Конструктор - " + GetType().Name);
    }

    public void Log(string messgae)
    {
        Console.WriteLine("Log string " + DateTime.Now + " " + messgae);
    }

}