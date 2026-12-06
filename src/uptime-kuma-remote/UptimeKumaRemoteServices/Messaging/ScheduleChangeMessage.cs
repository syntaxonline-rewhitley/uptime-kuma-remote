namespace UptimeKumaRemoteServices.Messaging
{
    public record ScheduleChangeMessage(int ScheduleId, string ChangeType)
    {
        public const string QueueName = "schedule-changes";
    }

    public static class ScheduleChangeType
    {
        public const string Created = "created";
        public const string Updated = "updated";
        public const string Deleted = "deleted";
        public const string MonitorsChanged = "monitors-changed";
    }
}
