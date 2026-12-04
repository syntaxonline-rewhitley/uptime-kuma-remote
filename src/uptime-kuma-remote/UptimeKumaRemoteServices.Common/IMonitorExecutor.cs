namespace UptimeKumaRemoteServices.Common;

public interface IMonitorExecutor
{
    void ValidateConfiguration(string configurationJson);

    Task<bool> ExecuteAsync(string configurationJson, CancellationToken cancellationToken = default);
}

public interface IMonitorExecutor<TConfigurationType>
{
    Task<bool> ExecuteAsync(TConfigurationType configuration, CancellationToken cancellationToken = default);
}
