namespace UptimeKumaRemoteServices.Services;

// Tracks each monitor's most recent execution result (from any schedule, or a manual /execute
// call) since the process started. In-memory only, like InMemoryConsoleLogRepository — a monitor
// has no entry here until it has actually run at least once.
public class MonitorStatusRepository
{
    private readonly object _lock = new();
    private readonly Dictionary<int, MonitorStatusEntry> _statuses = new();

    public void SetStatus(int monitorId, bool result, DateTimeOffset occurredAt)
    {
        lock (_lock)
        {
            _statuses[monitorId] = new MonitorStatusEntry(result, occurredAt);
        }
    }

    public MonitorStatusEntry? GetStatus(int monitorId)
    {
        lock (_lock)
        {
            return _statuses.GetValueOrDefault(monitorId);
        }
    }
}

public record MonitorStatusEntry(bool Result, DateTimeOffset OccurredAt);
