using UptimeKumaRemoteServices.Services;

namespace UptimeKumaRemoteServices.Commands
{

    public class MonitorResult
    {
        // Define properties for the monitor result here.
        public string MonitorType { get; set; }
        public bool Result { get; set; }
    }

    public class MonitorCommand : ICommand<MonitorResult>
    {
        public string MonitorType { get; set; }
    }
    public class MonitorCommandHandler : ICommandHandler<MonitorCommand, MonitorResult>
    {
        private readonly UptimeKumaService _uptimeKumaService;
        private readonly ExecutionFactory _executionFactory;

        public MonitorCommandHandler(UptimeKumaService uptimeKumaService, ExecutionFactory executionFactory)
        {
            _uptimeKumaService = uptimeKumaService;
            _executionFactory = executionFactory;
        }
        public async Task<MonitorResult> HandleAsync(MonitorCommand command)
        {
            // Implement the logic to handle the monitor command using the monitor executor.
            command.MonitorType = command.MonitorType; // Example of using the monitor type in the command.

            var executor = _executionFactory.CreateExecutor(command.MonitorType); // Create the appropriate executor based on the monitor type.

            var result = await executor.ExecuteAsync(); // Execute the monitor command using the executor.
            if (!result)
            {
                await _uptimeKumaService.NotifyKumaAsync(); // Notify Uptime Kuma after executing the command.
            }
            return new MonitorResult
            {
                MonitorType = command.MonitorType,
                Result = result
            };
        }
    }
}
