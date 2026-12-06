using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace UptimeKumaRemoteServices.Messaging
{
    // Consumes the "schedule-changes" queue so MonitorSchedulerBackgroundService can react
    // immediately. RabbitMQ is optional: if the broker can't be reached, StartAsync logs a
    // warning and returns rather than throwing, so the scheduler keeps running in polling-only
    // mode (polling alone is already correct, just up to one interval slower to notice a change).
    public class ScheduleChangeListener : IAsyncDisposable
    {
        private readonly ConnectionFactory _connectionFactory;
        private readonly ILogger<ScheduleChangeListener> _logger;
        private IConnection? _connection;
        private IChannel? _channel;

        public event Action<ScheduleChangeMessage>? MessageReceived;

        public ScheduleChangeListener(IConfiguration configuration, ILogger<ScheduleChangeListener> logger)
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

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                _connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
                _channel = await _connection.CreateChannelAsync(cancellationToken: cancellationToken);
                await _channel.QueueDeclareAsync(
                    ScheduleChangePublisher.QueueName, durable: true, exclusive: false, autoDelete: false, cancellationToken: cancellationToken);

                var consumer = new AsyncEventingBasicConsumer(_channel);
                consumer.ReceivedAsync += OnMessageReceivedAsync;
                await _channel.BasicConsumeAsync(ScheduleChangePublisher.QueueName, autoAck: true, consumer, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not connect to RabbitMQ; schedule changes will only be picked up by polling.");
            }
        }

        private Task OnMessageReceivedAsync(object sender, BasicDeliverEventArgs eventArgs)
        {
            try
            {
                var json = Encoding.UTF8.GetString(eventArgs.Body.ToArray());
                var message = JsonSerializer.Deserialize<ScheduleChangeMessage>(json);
                if (message is not null)
                {
                    MessageReceived?.Invoke(message);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to handle a schedule-changes message.");
            }

            return Task.CompletedTask;
        }

        public async ValueTask DisposeAsync()
        {
            if (_channel is not null)
            {
                await _channel.CloseAsync();
                _channel.Dispose();
            }

            if (_connection is not null)
            {
                await _connection.CloseAsync();
                _connection.Dispose();
            }
        }
    }
}
