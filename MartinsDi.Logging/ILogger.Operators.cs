namespace MartinsDi.Logging;

public partial interface ILogger {
    public static ILogger Combine(ILogger left, ILogger right) => new CombinedLogger(left, right);
}
file class CombinedLogger : ILogger {
    private readonly ILogger _left;
    private readonly ILogger _right;
    public CombinedLogger(ILogger left, ILogger right) {
        _left = left;
        _right = right;
    }
    public void Log(Log log, Func<Log, string>? formatter) {
        _left.Log(log, formatter);
        _right.Log(log, formatter);
    }
}
