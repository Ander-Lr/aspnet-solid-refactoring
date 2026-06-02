namespace SolidShopDemo.Services;

public class ConsoleLoggerService : ILoggerService
{
    public void SaveLog(string message)
    {
        Console.WriteLine($"[SolidShopDemo] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
    }
}
