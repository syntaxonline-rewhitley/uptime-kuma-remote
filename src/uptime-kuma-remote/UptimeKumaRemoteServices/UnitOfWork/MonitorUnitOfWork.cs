using UptimeKumaRemoteServices.Abstractions;
using UptimeKumaRemoteServices.Commands;
using UptimeKumaRemoteServices.Repository;
using UptimeKumaRemoteServices.Services;

namespace UptimeKumaRemoteServices.UnitOfWork
{
    public class MonitorUnitOfWork
    {
        private readonly ICommandHandler<ExecuteMonitorCommand, ExecuteMonitorResult> _executeMonitorCommandHandler;
        private readonly MonitorRepository _monitorRepository;
        private readonly ExecutionFactory _executionFactory;

        public MonitorUnitOfWork(ICommandHandler<ExecuteMonitorCommand, ExecuteMonitorResult> executeMonitorCommandHandler, MonitorRepository monitorRepository, ExecutionFactory executionFactory)
        {
            _executeMonitorCommandHandler = executeMonitorCommandHandler;
            _monitorRepository = monitorRepository;
            _executionFactory = executionFactory;
        }
        public async Task<MonitorDefinition> CreateMonitorAsync(MonitorDefinition monitorDefinition)
        {
            var result = await _monitorRepository.CreateAsync(ValidatedCopy(monitorDefinition));
            return result;
        }
        public async Task<MonitorDefinition?> UpdateMonitoryAsync(int id, MonitorDefinition monitorDefinition)
        {
            var result = await _monitorRepository.UpdateAsync(id, ValidatedCopy(monitorDefinition));
            return result;
        }
        public async Task<MonitorDefinition?> GetMonitorAsync(int id)
        {
            return await _monitorRepository.GetAsync(id);
        }

        public async Task<List<MonitorDefinition>> GetMonitorsAsync()
        {
            return await _monitorRepository.GetAllAsync();
        }
        public async Task<bool> DeleteMonitorAsync(int id)
        {
            var result = await _monitorRepository.DeleteAsync(id);
            return result;
        }

        public async Task<ExecuteMonitorResult> ExecuteMonitorCommandAsync(int id)
        {
            var command = new ExecuteMonitorCommand
            {
                MonitorId = id
            };
            var result = await _executeMonitorCommandHandler.HandleAsync(command);
            return result;
        }

        // Executors are keyed by lowercase type, so normalize here; also rejects bad type, configuration or push URL before anything is stored.
        private MonitorDefinition ValidatedCopy(MonitorDefinition input)
        {
            var monitorType = input.MonitorType.Trim().ToLowerInvariant();
            _executionFactory.CreateExecutor(monitorType).ValidateConfiguration(input.Configuration);
            UptimeKumaService.ValidatePushUrl(input.NotificationUrl);

            return new MonitorDefinition
            {
                Name = input.Name,
                MonitorType = monitorType,
                NotificationUrl = input.NotificationUrl,
                Configuration = input.Configuration
            };
        }
    }
}
