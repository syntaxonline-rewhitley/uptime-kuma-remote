using UptimeKumaRemoteServices.Abstractions;
using UptimeKumaRemoteServices.Services;

namespace UptimeKumaRemoteServices.Commands
{

    public class CreateMonitorResult
    {
        // Define properties for the monitor result here.
        public string MonitorType { get; set; }
    }

    public class CreateMonitorCommand : ICommand<CreateMonitorResult>
    {
        public string MonitorType { get; set; }
    }
    public class CreateMonitorCommandHandler : ICommandHandler<CreateMonitorCommand, CreateMonitorResult>
    {
        private readonly UptimeKumaService _uptimeKumaService;
        private readonly ExecutionFactory _executionFactory;

        public CreateMonitorCommandHandler(UptimeKumaService uptimeKumaService, ExecutionFactory executionFactory)
        {
            _uptimeKumaService = uptimeKumaService;
            _executionFactory = executionFactory;
        }
        public async Task<CreateMonitorResult> HandleAsync(CreateMonitorCommand command)
        {
            // Implement the logic to handle the monitor command using the monitor executor.
            command.MonitorType = command.MonitorType; // Example of using the monitor type in the command.

            var executor = _executionFactory.CreateExecutor(command.MonitorType); // Create the appropriate executor based on the monitor type.

            var result = await executor.ExecuteAsync(); // Execute the monitor command using the executor.
            if (!result)
            {
                await _uptimeKumaService.NotifyKumaAsync(); // Notify Uptime Kuma after executing the command.
            }
            return new CreateMonitorResult
            {
                MonitorType = command.MonitorType,
            };
        }
    }
}
