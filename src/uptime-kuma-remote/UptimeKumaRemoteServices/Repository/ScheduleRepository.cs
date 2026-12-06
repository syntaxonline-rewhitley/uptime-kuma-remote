using Microsoft.EntityFrameworkCore;

namespace UptimeKumaRemoteServices.Repository
{
    public class ScheduleDefinition
    {
        public int Id { get; set; }
        public required string Name { get; set; }

        // "interval" or "cron", normalized lowercase. Exactly one of IntervalSeconds/CronExpression
        // is populated depending on this value (enforced by ScheduleUnitOfWork, not here).
        public required string ScheduleType { get; set; }
        public int? IntervalSeconds { get; set; }
        public string? CronExpression { get; set; }
        public bool Enabled { get; set; } = true;

        // Optional allowed-time-window constraint, layered on top of whichever trigger (interval/cron)
        // fires the schedule. Null AllowedDaysOfWeek means every day is allowed; null AllowedTimeStart/End
        // means every time of day is allowed. Both time fields are set together or not at all.
        public List<DayOfWeek>? AllowedDaysOfWeek { get; set; }
        public TimeOnly? AllowedTimeStart { get; set; }
        public TimeOnly? AllowedTimeEnd { get; set; }
    }

    public class ScheduleMonitor
    {
        public int ScheduleId { get; set; }
        public int MonitorId { get; set; }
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

            existing.Name = scheduleDefinition.Name;
            existing.ScheduleType = scheduleDefinition.ScheduleType;
            existing.IntervalSeconds = scheduleDefinition.IntervalSeconds;
            existing.CronExpression = scheduleDefinition.CronExpression;
            existing.Enabled = scheduleDefinition.Enabled;
            existing.AllowedDaysOfWeek = scheduleDefinition.AllowedDaysOfWeek;
            existing.AllowedTimeStart = scheduleDefinition.AllowedTimeStart;
            existing.AllowedTimeEnd = scheduleDefinition.AllowedTimeEnd;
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

            _dbContext.ScheduleMonitors.RemoveRange(await _dbContext.ScheduleMonitors.Where(l => l.ScheduleId == scheduleId).ToListAsync());
            _dbContext.Schedules.Remove(existing);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        // Lets the future background service enumerate schedules (e.g. all enabled ones) instead of only fetching by id.
        // monitorId filters to the schedules that contain that monitor.
        public async Task<List<ScheduleDefinition>> GetAllAsync(int? monitorId = null, bool? enabled = null)
        {
            IQueryable<ScheduleDefinition> query = _dbContext.Schedules;
            if (monitorId.HasValue)
            {
                query = query.Where(s => _dbContext.ScheduleMonitors.Any(l => l.ScheduleId == s.Id && l.MonitorId == monitorId.Value));
            }

            if (enabled.HasValue)
            {
                query = query.Where(s => s.Enabled == enabled.Value);
            }

            return await query.OrderBy(s => s.Id).ToListAsync();
        }

        public async Task<List<MonitorDefinition>> GetMonitorsAsync(int scheduleId)
        {
            return await (from link in _dbContext.ScheduleMonitors
                          where link.ScheduleId == scheduleId
                          join monitor in _dbContext.Monitors on link.MonitorId equals monitor.Id
                          orderby monitor.Id
                          select monitor).ToListAsync();
        }

        public async Task<ScheduleMonitor> AddMonitorAsync(int scheduleId, int monitorId)
        {
            var existing = await _dbContext.ScheduleMonitors.FindAsync(scheduleId, monitorId);
            if (existing is not null)
            {
                return existing;
            }

            var link = new ScheduleMonitor { ScheduleId = scheduleId, MonitorId = monitorId };
            _dbContext.ScheduleMonitors.Add(link);
            await _dbContext.SaveChangesAsync();
            return link;
        }

        public async Task<bool> RemoveMonitorAsync(int scheduleId, int monitorId)
        {
            var existing = await _dbContext.ScheduleMonitors.FindAsync(scheduleId, monitorId);
            if (existing is null)
            {
                return false;
            }

            _dbContext.ScheduleMonitors.Remove(existing);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
