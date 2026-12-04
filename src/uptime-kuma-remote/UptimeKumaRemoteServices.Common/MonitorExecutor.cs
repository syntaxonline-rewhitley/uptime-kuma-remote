using System.Text.Json;

namespace UptimeKumaRemoteServices.Common;

public abstract class MonitorExecutor<TConfigurationType> : IMonitorExecutor, IMonitorExecutor<TConfigurationType>
    where TConfigurationType : class
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public void ValidateConfiguration(string configurationJson) => ParseConfiguration(configurationJson);

    public Task<bool> ExecuteAsync(string configurationJson, CancellationToken cancellationToken = default)
        => ExecuteAsync(ParseConfiguration(configurationJson), cancellationToken);

    public abstract Task<bool> ExecuteAsync(TConfigurationType configuration, CancellationToken cancellationToken = default);

    protected virtual void Validate(TConfigurationType configuration)
    {
    }

    private TConfigurationType ParseConfiguration(string configurationJson)
    {
        TConfigurationType? configuration;
        try
        {
            configuration = JsonSerializer.Deserialize<TConfigurationType>(configurationJson, JsonOptions);
        }
        catch (JsonException ex)
        {
            throw new MonitorValidationException($"Configuration is invalid: {ex.Message}", ex);
        }

        if (configuration is null)
        {
            throw new MonitorValidationException("Configuration must not be null.");
        }

        Validate(configuration);
        return configuration;
    }
}
