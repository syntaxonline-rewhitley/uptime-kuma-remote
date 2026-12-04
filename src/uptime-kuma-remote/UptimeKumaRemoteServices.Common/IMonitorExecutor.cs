namespace UptimeKumaRemoteServices.Common;

public interface IMonitorExecutor<TResultType>
{
    Task<TResultType> ExecuteAsync();
}
