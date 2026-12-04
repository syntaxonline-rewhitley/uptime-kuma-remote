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
            var monitorDefinition = await _monitorRepository.GetAsync(command.MonitorId);

            var executor = _executionFactory.CreateExecutor(monitorDefinition.MonitorType); // Create the appropriate executor based on the monitor type
                                                                                     // .

            var result = await executor.ExecuteAsync(); // Execute the monitor command using the executor.
            var url = $"{monitorDefinition.NotificationUrl}?status={(result?"Up":"Down")}"; // Get the notification URL from the monitor definition.

            await _uptimeKumaService.NotifyKumaAsync(url); // Notify Uptime Kuma after executing the command.

            return new ExecuteMonitorResult
            {
                MonitorId = command.MonitorId,
                Result = result
            };
        }
    }
}
