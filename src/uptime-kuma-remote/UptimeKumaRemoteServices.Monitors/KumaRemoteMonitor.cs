using System.Net.NetworkInformation;
using UptimeKumaRemoteServices.Common;
namespace UptimeKumaRemoteServices.Monitors;

public class KumaRemoteMonitorConfiguration
{
}

public class KumaRemoteMonitor : MonitorExecutor<KumaRemoteMonitorConfiguration>
{
    public override async Task<bool> ExecuteAsync(KumaRemoteMonitorConfiguration configuration, CancellationToken cancellationToken = default)=>await Task.FromResult(true);
}
