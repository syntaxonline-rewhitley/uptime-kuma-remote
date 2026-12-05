using Microsoft.EntityFrameworkCore;

namespace UptimeKumaRemoteServices.Repository
{
    public class ScheduleDefinition
    {
        public int Id { get; set; }
        public required int MonitorId { get; set; }
        public required int IntervalSeconds { get; set; }
        public bool Enabled { get; set; } = true;
    }

    public class ScheduleRepository
    {
        private readonly MonitorDbContext _dbContext;

        public ScheduleRepository(MonitorDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ScheduleDefinition> CreateAsync(ScheduleDefinition scheduleDefinition)
        {
            _dbContext.Schedules.Add(scheduleDefinition);
            await _dbContext.SaveChangesAsync();
            return scheduleDefinition;
        }

        public async Task<ScheduleDefinition?> GetAsync(int scheduleId)
        {
            return await _dbContext.Schedules.FindAsync(scheduleId);
        }

        public async Task<ScheduleDefinition?> UpdateAsync(int scheduleId, ScheduleDefinition scheduleDefinition)
        {
            var existing = await _dbContext.Schedules.FindAsync(scheduleId);
            if (existing is null)
            {
                return null;
            }

            existing.MonitorId = scheduleDefinition.MonitorId;
            existing.IntervalSeconds = scheduleDefinition.IntervalSeconds;
            existing.Enabled = scheduleDefinition.Enabled;
            await _dbContext.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int scheduleId)
        {
            var existing = await _dbContext.Schedules.FindAsync(scheduleId);
            if (existing is null)
            {
                return false;
            }

            _dbContext.Schedules.Remove(existing);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        // Lets the future background service enumerate schedules (e.g. all enabled ones) instead of only fetching by id.
        public async Task<List<ScheduleDefinition>> GetAllAsync(int? monitorId = null, bool? enabled = null)
        {
            IQueryable<ScheduleDefinition> query = _dbContext.Schedules;
            if (monitorId.HasValue)
            {
                query = query.Where(s => s.MonitorId == monitorId.Value);
            }

            if (enabled.HasValue)
            {
                query = query.Where(s => s.Enabled == enabled.Value);
            }

            return await query.ToListAsync();
        }
    }
}
