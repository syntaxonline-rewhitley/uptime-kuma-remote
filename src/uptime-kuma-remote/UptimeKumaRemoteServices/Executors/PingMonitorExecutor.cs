using System.Net.NetworkInformation;
using UptimeKumaRemoteServices.Common;
namespace UptimeKumaRemoteServices.MonitorExecutors;

public class PingMonitorConfiguration
{
    public required string Host { get; set; }
    public int TimeoutMs { get; set; } = 5000;
}

public class PingMonitorExecutor : MonitorExecutor<PingMonitorConfiguration>
{
    protected override void Validate(PingMonitorConfiguration configuration)
    {
        if (string.IsNullOrWhiteSpace(configuration.Host))
        {
            throw new MonitorValidationException("Ping configuration requires a non-empty 'host'.");
        }

        if (configuration.TimeoutMs is < 1 or > 60_000)
        {
            throw new MonitorValidationException("Ping configuration 'timeoutMs' must be between 1 and 60000.");
        }
    }

    public override async Task<bool> ExecuteAsync(PingMonitorConfiguration configuration, CancellationToken cancellationToken = default)
    {
        using var ping = new Ping();
        try
        {
            var reply = await ping.SendPingAsync(configuration.Host, TimeSpan.FromMilliseconds(configuration.TimeoutMs), cancellationToken: cancellationToken);
            return reply.Status == IPStatus.Success;
        }
        catch (PingException)
        {
            return false;
        }
    }
}
