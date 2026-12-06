namespace UptimeKumaRemoteServices.Logging;

public record ConsoleLogEntry(DateTimeOffset Timestamp, string Level, string Category, string Message, string? Exception);
