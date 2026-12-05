using UptimeKumaRemoteServices.Common;
using UptimeKumaRemoteServices.Repository;

namespace UptimeKumaRemoteServices.UnitOfWork
{
    public class ScheduleUnitOfWork
    {
        private const int MinIntervalSeconds = 1;
        private const int MaxIntervalSeconds = 86400; // 24h sanity cap, not a hard requirement

        private readonly ScheduleRepository _scheduleRepository;
        private readonly MonitorRepository _monitorRepository;

        public ScheduleUnitOfWork(ScheduleRepository scheduleRepository, MonitorRepository monitorRepository)
        {
            _scheduleRepository = scheduleRepository;
            _monitorRepository = monitorRepository;
        }

        public async Task<ScheduleDefinition> CreateScheduleAsync(ScheduleDefinition scheduleDefinition)
        {
            return await _scheduleRepository.CreateAsync(ValidatedCopy(scheduleDefinition));
        }

        public async Task<ScheduleDefinition?> UpdateScheduleAsync(int id, ScheduleDefinition scheduleDefinition)
        {
            return await _scheduleRepository.UpdateAsync(id, ValidatedCopy(scheduleDefinition));
        }

        public async Task<ScheduleDefinition?> GetScheduleAsync(int id)
        {
            return await _scheduleRepository.GetAsync(id);
        }

        public async Task<bool> DeleteScheduleAsync(int id)
        {
            return await _scheduleRepository.DeleteAsync(id);
        }

        public async Task<List<ScheduleDefinition>> GetSchedulesAsync(int? monitorId, bool? enabled)
        {
            return await _scheduleRepository.GetAllAsync(monitorId, enabled);
        }

        // Returns null when the schedule doesn't exist. Adding a monitor that is already in the schedule is a no-op.
        public async Task<ScheduleMonitor?> AddMonitorToScheduleAsync(int scheduleId, int monitorId)
        {
            if (await _scheduleRepository.GetAsync(scheduleId) is null)
            {
                return null;
            }

            if (await _monitorRepository.GetAsync(monitorId) is null)
            {
                throw new MonitorValidationException($"MonitorId {monitorId} does not reference an existing monitor.");
            }

            return await _scheduleRepository.AddMonitorAsync(scheduleId, monitorId);
        }

        // Returns null when the schedule doesn't exist.
        public async Task<List<MonitorDefinition>?> GetScheduleMonitorsAsync(int scheduleId)
        {
            if (await _scheduleRepository.GetAsync(scheduleId) is null)
            {
                return null;
            }

            return await _scheduleRepository.GetMonitorsAsync(scheduleId);
        }

        public async Task<bool> RemoveMonitorFromScheduleAsync(int scheduleId, int monitorId)
        {
            return await _scheduleRepository.RemoveMonitorAsync(scheduleId, monitorId);
        }

        // Rejects a bad interval before anything is stored.
        private static ScheduleDefinition ValidatedCopy(ScheduleDefinition input)
        {
            if (input.IntervalSeconds < MinIntervalSeconds || input.IntervalSeconds > MaxIntervalSeconds)
            {
                throw new MonitorValidationException(
                    $"IntervalSeconds must be between {MinIntervalSeconds} and {MaxIntervalSeconds}.");
            }

            return new ScheduleDefinition
            {
                IntervalSeconds = input.IntervalSeconds,
                Enabled = input.Enabled
            };
        }
    }
}
