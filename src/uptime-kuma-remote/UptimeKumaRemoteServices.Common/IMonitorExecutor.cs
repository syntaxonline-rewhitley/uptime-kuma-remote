namespace UptimeKumaRemoteServices.Common;

public interface IMonitorExecutor<TConfigurationType>
{
    Task<bool> ExecuteAsync(TConfigurationType configuration);
}
