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

        public async Task<MonitorDefinition> GetAsync(int monitorId)
        {
            // Simulate fetching a monitor definition from a data source.
            return new MonitorDefinition
            {
                Id = monitorId,
                MonitorType = "ping", // Example monitor type
                NotificationUrl = "http://example.com/notify" // Example notification URL
            };
        }

        public async Task<MonitorDefinition> UpdateAsync(int monitorId, MonitorDefinition monitorDefinition)
        {
            // Simulate updating a monitor definition in a data source.
            monitorDefinition.Id = monitorId;
            return monitorDefinition;
        }

        public async Task<bool> DeleteAsync(int monitorId)
        {
            // Simulate deleting a monitor definition from a data source.
            return true;
        }   
    }
}
