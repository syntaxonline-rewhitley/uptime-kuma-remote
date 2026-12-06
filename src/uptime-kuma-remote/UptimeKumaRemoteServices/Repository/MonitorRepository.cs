using Microsoft.EntityFrameworkCore;

namespace UptimeKumaRemoteServices.Repository
{
    public class MonitorDefinition
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string MonitorType { get; set; }
        public required string NotificationUrl { get; set; }
        public required object Configuration { get; set; }
    }

    public class MonitorRepository
    {
        private readonly MonitorDbContext _dbContext;

        public MonitorRepository(MonitorDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<MonitorDefinition> CreateAsync(MonitorDefinition monitorDefinition)
        {
            _dbContext.Monitors.Add(monitorDefinition);
            await _dbContext.SaveChangesAsync();
            return monitorDefinition;
        }

        public async Task<MonitorDefinition?> GetAsync(int monitorId)
        {
            return await _dbContext.Monitors.FindAsync(monitorId);
        }

        public async Task<List<MonitorDefinition>> GetAllAsync()
        {
            return await _dbContext.Monitors.OrderBy(m => m.Id).ToListAsync();
        }

        public async Task<MonitorDefinition?> UpdateAsync(int monitorId, MonitorDefinition monitorDefinition)
        {
            var existing = await _dbContext.Monitors.FindAsync(monitorId);
            if (existing is null)
            {
                return null;
            }

            existing.Name = monitorDefinition.Name;
            existing.MonitorType = monitorDefinition.MonitorType;
            existing.NotificationUrl = monitorDefinition.NotificationUrl;
            existing.Configuration = monitorDefinition.Configuration;
            await _dbContext.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int monitorId)
        {
            var existing = await _dbContext.Monitors.FindAsync(monitorId);
            if (existing is null)
            {
                return false;
            }

            _dbContext.ScheduleMonitors.RemoveRange(await _dbContext.ScheduleMonitors.Where(l => l.MonitorId == monitorId).ToListAsync());
            _dbContext.Monitors.Remove(existing);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
