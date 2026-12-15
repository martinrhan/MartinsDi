namespace MartinsDi.Logging;

public class TextFileLogger : ILogger {
    private readonly string _filePath;
    public TextFileLogger(string filePath) {
        _filePath = filePath;
    }
    public void Log(Log log, Func<Log, string>? formatter) {
        string message = formatter != null ? formatter(log) : log.ToString();
        File.AppendAllText(_filePath, message + Environment.NewLine);
    }
}