namespace UptimeKumaRemoteServices.Common;

public class MonitorValidationException : Exception
{
    public MonitorValidationException(string message) : base(message)
    {
    }

    public MonitorValidationException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
