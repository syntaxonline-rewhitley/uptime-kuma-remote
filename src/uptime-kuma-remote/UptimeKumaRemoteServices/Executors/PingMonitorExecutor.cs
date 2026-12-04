using UptimeKumaRemoteServices.Common;
namespace UptimeKumaRemoteServices.MonitorExecutors;

public class PingMonitorConfiguration
{
    public string Host { get; set; }
    public int Time { get; set; }
}
public class PingMonitorExecutor:IMonitorExecutor<PingMonitorConfiguration>
{
    public Task<bool> ExecuteAsync(PingMonitorConfiguration configuration)
    {
        // Implement the ping logic here
        return Task.FromResult(true);
    }
}
