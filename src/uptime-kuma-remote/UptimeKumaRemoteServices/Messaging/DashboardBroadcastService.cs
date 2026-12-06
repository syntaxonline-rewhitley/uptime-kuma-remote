using Microsoft.AspNetCore.SignalR;
using UptimeKumaRemoteServices.Logging;
using UptimeKumaRemoteServices.Services;

namespace UptimeKumaRemoteServices.Messaging
{
    // Bridges the two RabbitMQ queues to connected dashboard clients over SignalR, and records the
    // same events into InMemoryConsoleLogRepository and MonitorStatusRepository. The listeners are
    // shared singletons (MonitorSchedulerBackgroundService also subscribes to the schedule one),
    // so StartAsync here is just one more idempotent call, not a second connection.
    public class DashboardBroadcastService : IHostedService
    {
        private readonly RabbitMqListener<ScheduleChangeMessage> _scheduleListener;
        private readonly RabbitMqListener<MonitorExecutionMessage> _executionListener;
        private readonly IHubContext<DashboardHub> _hubContext;
        private readonly InMemoryConsoleLogRepository _logRepository;
        private readonly MonitorStatusRepository _statusRepository;

        public DashboardBroadcastService(
            RabbitMqListener<ScheduleChangeMessage> scheduleListener,
            RabbitMqListener<MonitorExecutionMessage> executionListener,
            IHubContext<DashboardHub> hubContext,
            InMemoryConsoleLogRepository logRepository,
            MonitorStatusRepository statusRepository)
        {
            _scheduleListener = scheduleListener;
            _executionListener = executionListener;
            _hubContext = hubContext;
            _logRepository = logRepository;
            _statusRepository = statusRepository;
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
            _logRepository.Add(new ConsoleLogEntry(DateTimeOffset.UtcNow, "Information", "ScheduleChanged", $"Schedule #{message.ScheduleId} {message.ChangeType}", null));
            _ = _hubContext.Clients.All.SendAsync("ScheduleChanged", message);
        }

        private void OnMonitorExecuted(MonitorExecutionMessage message)
        {
            _statusRepository.SetStatus(message.MonitorId, message.Result, message.OccurredAt);
            _logRepository.Add(new ConsoleLogEntry(
                DateTimeOffset.UtcNow,
                message.Result ? "Information" : "Warning",
                "MonitorExecuted",
                $"Monitor '{message.MonitorName}' (#{message.MonitorId}) executed: {(message.Result ? "up" : "down")}",
                null));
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
