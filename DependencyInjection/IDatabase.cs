public interface IDatabase
{
    void Save();
}
public class FireBirdDatabase : IDatabase
{
    private readonly ILogger _logger;
    public FireBirdDatabase(ILogger logger)
    {
        _logger = logger;
        Console.WriteLine("Конструктор - " + GetType().Name);
    }
    public void Save()
    {
        Console.WriteLine("Вызван метод Save у FireBirdDatabase");
        _logger.Log("Данные сохранены в бд FB");
    }
}
