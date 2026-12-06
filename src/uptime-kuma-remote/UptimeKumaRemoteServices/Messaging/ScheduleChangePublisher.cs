using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace UptimeKumaRemoteServices.Messaging
{
    // Publishes a lightweight "a schedule changed" nudge so MonitorSchedulerBackgroundService can
    // re-sync immediately instead of waiting for its next poll tick. RabbitMQ is an optional
    // latency optimization here, not a dependency the API relies on: a broker outage must never
    // add latency or failure risk to a Schedule write, so Publish never throws and is never
    // awaited by its caller (mirrors how UptimeKumaService.NotifyKumaAsync logs push failures
    // instead of throwing).
    public class ScheduleChangePublisher
    {
        public const string QueueName = "schedule-changes";

        private readonly ConnectionFactory _connectionFactory;
        private readonly ILogger<ScheduleChangePublisher> _logger;

        public ScheduleChangePublisher(IConfiguration configuration, ILogger<ScheduleChangePublisher> logger)
        {
            _logger = logger;
            _connectionFactory = new ConnectionFactory
            {
                HostName = configuration.GetValue("RabbitMq:Host", "localhost")!,
                Port = configuration.GetValue("RabbitMq:Port", 5672),
                UserName = configuration.GetValue("RabbitMq:Username", "guest")!,
                Password = configuration.GetValue("RabbitMq:Password", "guest")!,
                RequestedConnectionTimeout = TimeSpan.FromSeconds(2),
            };
        }

        public void Publish(int scheduleId, string changeType)
        {
            // Fire-and-forget: the caller (ScheduleUnitOfWork) must not wait on, or fail because
            // of, a broker that is slow or unreachable.
            _ = PublishInternalAsync(scheduleId, changeType);
        }

        private async Task PublishInternalAsync(int scheduleId, string changeType)
        {
            try
            {
                using var connection = await _connectionFactory.CreateConnectionAsync();
                using var channel = await connection.CreateChannelAsync();
                await channel.QueueDeclareAsync(QueueName, durable: true, exclusive: false, autoDelete: false);

                var message = new ScheduleChangeMessage(scheduleId, changeType);
                var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
                await channel.BasicPublishAsync(exchange: string.Empty, routingKey: QueueName, body: body);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to publish schedule change ({ScheduleId}, {ChangeType}) to RabbitMQ.", scheduleId, changeType);
            }
        }
    }
}
