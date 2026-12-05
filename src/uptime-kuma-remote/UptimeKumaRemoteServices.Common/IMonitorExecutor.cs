namespace UptimeKumaRemoteServices.Common;

public interface IMonitorExecutor
{
    void ValidateConfiguration(object configuration);

    Task<bool> ExecuteAsync(object configuration, CancellationToken cancellationToken = default);
}

public interface IMonitorExecutor<TConfigurationType>
{
    Task<bool> ExecuteAsync(TConfigurationType configuration, CancellationToken cancellationToken = default);
}
