using Microsoft.AspNetCore.SignalR;

namespace UptimeKumaRemoteServices.Messaging
{
    // Bridges the two RabbitMQ queues to connected dashboard clients over SignalR. The listeners
    // are shared singletons (MonitorSchedulerBackgroundService also subscribes to the schedule
    // one), so StartAsync here is just one more idempotent call, not a second connection.
    public class DashboardBroadcastService : IHostedService
    {
        private readonly RabbitMqListener<ScheduleChangeMessage> _scheduleListener;
        private readonly RabbitMqListener<MonitorExecutionMessage> _executionListener;
        private readonly IHubContext<DashboardHub> _hubContext;

        public DashboardBroadcastService(
            RabbitMqListener<ScheduleChangeMessage> scheduleListener,
            RabbitMqListener<MonitorExecutionMessage> executionListener,
            IHubContext<DashboardHub> hubContext)
        {
            _scheduleListener = scheduleListener;
            _executionListener = executionListener;
            _hubContext = hubContext;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _scheduleListener.MessageReceived += OnScheduleChanged;
            _executionListener.MessageReceived += OnMonitorExecuted;

            await _scheduleListener.StartAsync(cancellationToken);
            await _executionListener.StartAsync(cancellationToken);
        }

        private void OnScheduleChanged(ScheduleChangeMessage message)
        {
            _ = _hubContext.Clients.All.SendAsync("ScheduleChanged", message);
        }

        private void OnMonitorExecuted(MonitorExecutionMessage message)
        {
            _ = _hubContext.Clients.All.SendAsync("MonitorExecuted", message);
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _scheduleListener.MessageReceived -= OnScheduleChanged;
            _executionListener.MessageReceived -= OnMonitorExecuted;
            return Task.CompletedTask;
        }
    }
}
