using UptimeKumaRemoteServices.Common;
using UptimeKumaRemoteServices.Repository;
using CronExpression = Cronos.CronExpression;
using CronFormatException = Cronos.CronFormatException;

namespace UptimeKumaRemoteServices.UnitOfWork
{
    public class ScheduleUnitOfWork
    {
        private const int MinIntervalSeconds = 1;
        private const int MaxIntervalSeconds = 86400; // 24h sanity cap, not a hard requirement

        private const string IntervalType = "interval";
        private const string CronType = "cron";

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

        // Rejects a bad trigger (interval/cron) or allowed-window constraint before anything is stored.
        private static ScheduleDefinition ValidatedCopy(ScheduleDefinition input)
        {
            var scheduleType = input.ScheduleType.Trim().ToLowerInvariant();

            int? intervalSeconds = null;
            string? cronExpression = null;

            switch (scheduleType)
            {
                case IntervalType:
                    if (input.IntervalSeconds is null || input.IntervalSeconds < MinIntervalSeconds || input.IntervalSeconds > MaxIntervalSeconds)
                    {
                        throw new MonitorValidationException(
                            $"IntervalSeconds must be between {MinIntervalSeconds} and {MaxIntervalSeconds} for an '{IntervalType}' schedule.");
                    }

                    intervalSeconds = input.IntervalSeconds;
                    break;

                case CronType:
                    if (string.IsNullOrWhiteSpace(input.CronExpression))
                    {
                        throw new MonitorValidationException($"CronExpression is required for a '{CronType}' schedule.");
                    }

                    try
                    {
                        CronExpression.Parse(input.CronExpression);
                    }
                    catch (CronFormatException ex)
                    {
                        throw new MonitorValidationException($"CronExpression is invalid: {ex.Message}", ex);
                    }

                    cronExpression = input.CronExpression;
                    break;

                default:
                    throw new MonitorValidationException($"ScheduleType '{scheduleType}' is not supported. Use '{IntervalType}' or '{CronType}'.");
            }

            var allowedDaysOfWeek = ValidatedAllowedDaysOfWeek(input.AllowedDaysOfWeek);
            ValidateAllowedTimeWindow(input.AllowedTimeStart, input.AllowedTimeEnd);

            return new ScheduleDefinition
            {
                Name = input.Name,
                ScheduleType = scheduleType,
                IntervalSeconds = intervalSeconds,
                CronExpression = cronExpression,
                Enabled = input.Enabled,
                AllowedDaysOfWeek = allowedDaysOfWeek,
                AllowedTimeStart = input.AllowedTimeStart,
                AllowedTimeEnd = input.AllowedTimeEnd
            };
        }

        private static List<DayOfWeek>? ValidatedAllowedDaysOfWeek(List<DayOfWeek>? input)
        {
            if (input is null)
            {
                return null;
            }

            if (input.Count == 0)
            {
                throw new MonitorValidationException("AllowedDaysOfWeek must not be empty; omit it entirely to allow every day.");
            }

            return input.Distinct().ToList();
        }

        private static void ValidateAllowedTimeWindow(TimeOnly? start, TimeOnly? end)
        {
            if (start.HasValue != end.HasValue)
            {
                throw new MonitorValidationException("AllowedTimeStart and AllowedTimeEnd must both be set together, or both omitted.");
            }
        }
    }
}
