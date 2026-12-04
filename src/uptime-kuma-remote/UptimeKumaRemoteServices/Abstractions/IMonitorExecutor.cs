namespace UptimeKumaRemoteServices.Abstractions;

public interface IMonitorExecutor
{
    Task<bool> ExecuteAsync();
}
