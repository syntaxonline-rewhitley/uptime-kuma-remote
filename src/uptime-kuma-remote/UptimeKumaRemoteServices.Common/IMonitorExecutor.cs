namespace UptimeKumaRemoteServices.Common;

public interface IMonitorExecutor
{
    Task<bool> ExecuteAsync();
}
