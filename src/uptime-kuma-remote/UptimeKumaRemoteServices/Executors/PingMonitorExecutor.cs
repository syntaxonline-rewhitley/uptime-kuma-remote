using UptimeKumaRemoteServices.Common;
namespace UptimeKumaRemoteServices.MonitorExecutors;

public class PingMonitorExecutor:IMonitorExecutor
{
    public Task<bool> ExecuteAsync()
    {
        // Implement the ping logic here
        return Task.FromResult(true);
    }
}
