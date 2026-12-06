namespace UptimeKumaRemoteServices.Messaging
{
    public record MonitorExecutionMessage(int MonitorId, string MonitorName, bool Result, DateTimeOffset OccurredAt)
    {
        public const string QueueName = "monitor-executions";
    }
}
