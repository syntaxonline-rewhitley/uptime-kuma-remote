using System.Text.Json;

namespace UptimeKumaRemoteServices.Common;

public abstract class MonitorExecutor<TConfigurationType> : IMonitorExecutor, IMonitorExecutor<TConfigurationType>
    where TConfigurationType : class
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public void ValidateConfiguration(object configuration) => ParseConfiguration(configuration);

    public Task<bool> ExecuteAsync(object configuration, CancellationToken cancellationToken = default)
        => ExecuteAsync(ParseConfiguration(configuration), cancellationToken);

    public abstract Task<bool> ExecuteAsync(TConfigurationType configuration, CancellationToken cancellationToken = default);

    protected virtual void Validate(TConfigurationType configuration)
    {
    }

    // Configuration arrives as a JsonElement when bound from a request body or loaded from storage, but may already be typed.
    private TConfigurationType ParseConfiguration(object? configuration)
    {
        TConfigurationType? parsed;
        try
        {
            parsed = configuration switch
            {
                null => null,
                TConfigurationType typed => typed,
                JsonElement { ValueKind: JsonValueKind.Undefined or JsonValueKind.Null } => null,
                JsonElement element => element.Deserialize<TConfigurationType>(JsonOptions),
                _ => JsonSerializer.SerializeToElement(configuration, JsonOptions).Deserialize<TConfigurationType>(JsonOptions)
            };
        }
        catch (JsonException ex)
        {
            throw new MonitorValidationException($"Configuration is invalid: {ex.Message}", ex);
        }

        if (parsed is null)
        {
            throw new MonitorValidationException("Configuration must be a JSON object.");
        }

        Validate(parsed);
        return parsed;
    }
}
