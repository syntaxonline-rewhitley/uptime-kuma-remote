namespace UptimeKumaRemoteServices.Logging;

// Mirrors the built-in console logger but writes to InMemoryConsoleLogRepository instead of
// stdout, so the app's own log stream can be replayed from the UI.
public class InMemoryLoggerProvider : ILoggerProvider
{
    private readonly InMemoryConsoleLogRepository _repository;

    public InMemoryLoggerProvider(InMemoryConsoleLogRepository repository)
    {
        _repository = repository;
    }

    public ILogger CreateLogger(string categoryName) => new InMemoryLogger(categoryName, _repository);

    public void Dispose()
    {
    }

    private sealed class InMemoryLogger : ILogger
    {
        private readonly string _categoryName;
        private readonly InMemoryConsoleLogRepository _repository;

        public InMemoryLogger(string categoryName, InMemoryConsoleLogRepository repository)
        {
            _categoryName = categoryName;
            _repository = repository;
        }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
            {
                return;
            }

            _repository.Add(new ConsoleLogEntry(DateTimeOffset.UtcNow, logLevel.ToString(), _categoryName, formatter(state, exception), exception?.ToString()));
        }
    }
}
