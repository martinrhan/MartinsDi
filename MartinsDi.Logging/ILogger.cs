using System;
using System.Collections.Generic;
using System.Text;

namespace MartinsDi.Logging;

public partial interface ILogger {
    public void Log(Log log, Func<Log, string>? formatter = null);
}

public record class Log {
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
    public LogLevel Level { get; init; }
    public string? Scope { get; init; }
    public string? EventId { get; init; }
    public string? Message { get; init; }
    public Exception? Exception { get; init; }
    public override string ToString() {
        string str = $"[{Timestamp:O}] [{Level}] [{Scope}] [{EventId}] {Message}";
        if (Exception != null) str += Environment.NewLine + Exception.ToString();
        return str;
    }
}

public enum LogLevel : byte {
    None = 0,
    Trace = 1,
    Debug = 0b10,
    Information = 0b100,
    Warning = 0b1000,
    Error = 0b10000,
    Critical = 0b100000,
    All = byte.MaxValue
}
