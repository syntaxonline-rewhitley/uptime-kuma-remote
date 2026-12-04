namespace UptimeKumaRemoteServices.Repository
{
    public class MonitorDefinition
    {
        public int Id { get; set; }
        public string MonitorType { get; set; }
        public string NotificationUrl { get; set; }

    }
    public class MonitorRepository
    {
        public async Task<MonitorDefinition> CreateAsync(MonitorDefinition monitorDefinition)
        {
            monitorDefinition.Id = new Random().Next(1, 1000); // Simulate ID generation
            return monitorDefinition;
        }
    }
}
