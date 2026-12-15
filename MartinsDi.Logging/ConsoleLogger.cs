namespace MartinsDi.Logging;

public class ConsoleLogger : ILogger {
    public void Log(Log log, Func<Log, string>? formatter) {
        string message = formatter != null ? formatter(log) : log.ToString();
        Console.WriteLine(message);
    }
}