namespace UptimeKumaRemoteServices.Logging;

// Holds every log entry emitted since the process started, up to MaxEntries, so the UI can show
// "all logs received while the server was up" without a separate log-shipping setup. Oldest
// entries are dropped once the cap is hit; this is a ring buffer, not durable storage.
public class InMemoryConsoleLogRepository
{
    private readonly int _capacity;
    private readonly Queue<ConsoleLogEntry> _entries = new();
    private readonly object _lock = new();

    public InMemoryConsoleLogRepository(IConfiguration configuration)
    {
        _capacity = configuration.GetValue("ConsoleLog:MaxEntries", 1000);
    }

    public void Add(ConsoleLogEntry entry)
    {
        lock (_lock)
        {
            _entries.Enqueue(entry);
            while (_entries.Count > _capacity)
            {
                _entries.Dequeue();
            }
        }
    }

    public IReadOnlyList<ConsoleLogEntry> GetAll()
    {
        lock (_lock)
        {
            return _entries.ToArray();
        }
    }
}
