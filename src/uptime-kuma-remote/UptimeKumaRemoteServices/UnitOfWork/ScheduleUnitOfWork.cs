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
            return await _scheduleRepository.CreateAsync(await ValidatedCopyAsync(scheduleDefinition));
        }

        public async Task<ScheduleDefinition?> UpdateScheduleAsync(int id, ScheduleDefinition scheduleDefinition)
        {
            return await _scheduleRepository.UpdateAsync(id, await ValidatedCopyAsync(scheduleDefinition));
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

        // Rejects a bad interval or a MonitorId that doesn't reference an existing monitor before anything is stored.
        private async Task<ScheduleDefinition> ValidatedCopyAsync(ScheduleDefinition input)
        {
            if (input.IntervalSeconds < MinIntervalSeconds || input.IntervalSeconds > MaxIntervalSeconds)
            {
                throw new MonitorValidationException(
                    $"IntervalSeconds must be between {MinIntervalSeconds} and {MaxIntervalSeconds}.");
            }

            var monitor = await _monitorRepository.GetAsync(input.MonitorId);
            if (monitor is null)
            {
                throw new MonitorValidationException($"MonitorId {input.MonitorId} does not reference an existing monitor.");
            }

            return new ScheduleDefinition
            {
                MonitorId = input.MonitorId,
                IntervalSeconds = input.IntervalSeconds,
                Enabled = input.Enabled
            };
        }
    }
}
