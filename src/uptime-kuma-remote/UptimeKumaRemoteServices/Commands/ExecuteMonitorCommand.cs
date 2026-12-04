using UptimeKumaRemoteServices.Abstractions;
using UptimeKumaRemoteServices.Services;
using UptimeKumaRemoteServices.Repository;
namespace UptimeKumaRemoteServices.Commands
{

    public class ExecuteMonitorResult
    {
        // Define properties for the monitor result here.
        public int MonitorId { get; set; }
        public bool Result { get; set; }
    }

    public class ExecuteMonitorCommand : ICommand<ExecuteMonitorResult>
    {
        public int MonitorId { get; set; }
    }
    public class ExecuteMonitorCommandHandler : ICommandHandler<ExecuteMonitorCommand, ExecuteMonitorResult>
    {
        private readonly UptimeKumaService _uptimeKumaService;
        private readonly ExecutionFactory _executionFactory;
        private readonly MonitorRepository _monitorRepository;

        public ExecuteMonitorCommandHandler(UptimeKumaService uptimeKumaService, ExecutionFactory executionFactory, MonitorRepository monitorRepository)
        {
            _uptimeKumaService = uptimeKumaService;
            _executionFactory = executionFactory;
            _monitorRepository = monitorRepository;
        }
        public async Task<ExecuteMonitorResult> HandleAsync(ExecuteMonitorCommand command)
        {
            // Implement the logic to handle the monitor command using the monitor executor.
            var monitorDefinition = await _monitorRepository.GetAsync(command.MonitorId)
                ?? throw new KeyNotFoundException($"Monitor {command.MonitorId} was not found.");

            var executor = _executionFactory.CreateExecutor(monitorDefinition.MonitorType);

            var result = await executor.ExecuteAsync(monitorDefinition.Configuration);

            await _uptimeKumaService.NotifyKumaAsync(monitorDefinition.NotificationUrl, result); // Notify Uptime Kuma after executing the command.

            return new ExecuteMonitorResult
            {
                MonitorId = command.MonitorId,
                Result = result
            };
        }
    }
}
