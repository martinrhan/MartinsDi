namespace MartinsDi.Logging;

public static class ILoggerExtensions {
    extension(ILogger @this) {
        public ILogger DefaultLevel(LogLevel level) => new DefaultLevelLogger(@this, level);
        public ILogger DefaultScope(string scope) => new DefaultScopeLogger(@this, scope);
        public ILogger DefaultEventId(string eventId) => new DefaultEventIdLogger(@this, eventId);
        public ILogger DefaultFormatter(Func<Log, string> formatter) => new DefaultFomatterLogger(@this, formatter);

        public ILogger Fallback(ILogger fallback, Func<Log, Exception, Log>? handler = null) => new FallbackLogger(@this, fallback, handler);
        public ILogger CombineWith(ILogger other) => ILogger.Combine(@this, other);

        public ILogger Filter(Func<Log, bool> predicate) => new FilteredLogger(@this, predicate);
        public ILogger FilterLevel(LogLevel level) => new FilteredLogger(@this, log => (log.Level & level) != 0);
    }
}
file class DefaultScopeLogger : ILogger {
    private readonly ILogger _logger;
    private readonly string _scope;
    public DefaultScopeLogger(ILogger logger, string scope) {
        _logger = logger;
        _scope = scope;
    }
    public void Log(Log log, Func<Log, string>? formatter) {
        if (log.Scope == null) log = log with { Scope = _scope };
        _logger.Log(log, formatter);
    }
}
file class DefaultEventIdLogger : ILogger {
    private readonly ILogger _logger;
    private readonly string _eventId;
    public DefaultEventIdLogger(ILogger logger, string eventId) {
        _logger = logger;
        _eventId = eventId;
    }
    public void Log(Log log, Func<Log, string>? formatter) {
        if (log.EventId == null) log = log with { EventId = _eventId };
        _logger.Log(log, formatter);
    }
}
file class DefaultLevelLogger : ILogger {
    private readonly ILogger _logger;
    private readonly LogLevel _level;
    public DefaultLevelLogger(ILogger logger, LogLevel level) {
        _logger = logger;
        _level = level;
    }
    public void Log(Log log, Func<Log, string>? formatter) {
        if (log.Level == LogLevel.None) log = log with { Level = _level };
        _logger.Log(log, formatter);
    }
}
file class DefaultFomatterLogger : ILogger {
    private readonly ILogger _logger;
    private readonly Func<Log, string> _formatter;
    public DefaultFomatterLogger(ILogger logger, Func<Log, string> formatter) {
        _logger = logger;
        _formatter = formatter;
    }
    public void Log(Log log, Func<Log, string>? formatter) {
        if (formatter == null) formatter = _formatter;
        _logger.Log(log, formatter);
    }
}
file class FallbackLogger : ILogger {
    private readonly ILogger _primary;
    private readonly ILogger _fallback;
    private readonly Func<Log, Exception, Log>? _handler;
    public FallbackLogger(ILogger primary, ILogger fallback, Func<Log, Exception, Log>? handler = null) {
        _primary = primary;
        _fallback = fallback;
        _handler = handler;
    }
    public void Log(Log log, Func<Log, string>? formatter) {
        try {
            _primary.Log(log, formatter);
        } catch (Exception ex) {
            if (_handler != null) log = _handler(log, ex);
            _fallback.Log(log, formatter);
        }
    }
}
file class FilteredLogger : ILogger {
    private readonly ILogger _logger;
    private readonly Func<Log, bool> _predicate;
    public FilteredLogger(ILogger logger, Func<Log, bool> predicate) {
        _logger = logger;
        _predicate = predicate;
    }
    public void Log(Log log, Func<Log, string>? formatter) {
        if (_predicate(log)) _logger.Log(log, formatter);
    }
}
