using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace UptimeKumaRemoteServices.Messaging
{
    // Fire-and-forget publisher for a single RabbitMQ queue carrying messages of type TMessage.
    // RabbitMQ is an optional latency optimization, never a hard dependency, for anything this
    // app publishes: a broker outage must never add latency or failure risk to the caller, so
    // Publish never throws and is never awaited (mirrors how UptimeKumaService.NotifyKumaAsync
    // logs push failures instead of throwing).
    public class RabbitMqPublisher<TMessage>
    {
        private readonly ConnectionFactory _connectionFactory;
        private readonly string _queueName;
        private readonly ILogger<RabbitMqPublisher<TMessage>> _logger;

        public RabbitMqPublisher(IConfiguration configuration, string queueName, ILogger<RabbitMqPublisher<TMessage>> logger)
        {
            _queueName = queueName;
            _logger = logger;
            _connectionFactory = RabbitMqConnectionFactory.Create(configuration);
        }

        public void Publish(TMessage message)
        {
            _ = PublishInternalAsync(message);
        }

        private async Task PublishInternalAsync(TMessage message)
        {
            try
            {
                using var connection = await _connectionFactory.CreateConnectionAsync();
                using var channel = await connection.CreateChannelAsync();
                await channel.QueueDeclareAsync(_queueName, durable: true, exclusive: false, autoDelete: false);

                var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
                await channel.BasicPublishAsync(exchange: string.Empty, routingKey: _queueName, body: body);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to publish a {MessageType} message to RabbitMQ queue {QueueName}.", typeof(TMessage).Name, _queueName);
            }
        }
    }
}
