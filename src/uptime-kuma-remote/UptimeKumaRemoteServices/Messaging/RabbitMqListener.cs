using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace UptimeKumaRemoteServices.Messaging
{
    // Consumes a single RabbitMQ queue carrying messages of type TMessage. RabbitMQ is optional:
    // if the broker can't be reached, StartAsync logs a warning and returns rather than throwing.
    // StartAsync is idempotent so multiple hosted services can safely share one listener instance
    // and each call it on their own startup without racing to open a second connection.
    public class RabbitMqListener<TMessage> : IAsyncDisposable
    {
        private readonly ConnectionFactory _connectionFactory;
        private readonly string _queueName;
        private readonly ILogger<RabbitMqListener<TMessage>> _logger;
        private readonly SemaphoreSlim _startLock = new(1, 1);
        private IConnection? _connection;
        private IChannel? _channel;

        public event Action<TMessage>? MessageReceived;

        public RabbitMqListener(IConfiguration configuration, string queueName, ILogger<RabbitMqListener<TMessage>> logger)
        {
            _queueName = queueName;
            _logger = logger;
            _connectionFactory = RabbitMqConnectionFactory.Create(configuration);
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await _startLock.WaitAsync(cancellationToken);
            try
            {
                if (_channel is not null)
                {
                    return;
                }

                _connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
                _channel = await _connection.CreateChannelAsync(cancellationToken: cancellationToken);
                await _channel.QueueDeclareAsync(
                    _queueName, durable: true, exclusive: false, autoDelete: false, cancellationToken: cancellationToken);

                var consumer = new AsyncEventingBasicConsumer(_channel);
                consumer.ReceivedAsync += OnMessageReceivedAsync;
                await _channel.BasicConsumeAsync(_queueName, autoAck: true, consumer, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not connect to RabbitMQ queue {QueueName}; messages will not be received.", _queueName);
            }
            finally
            {
                _startLock.Release();
            }
        }

        private Task OnMessageReceivedAsync(object sender, BasicDeliverEventArgs eventArgs)
        {
            try
            {
                var json = Encoding.UTF8.GetString(eventArgs.Body.ToArray());
                var message = JsonSerializer.Deserialize<TMessage>(json);
                if (message is not null)
                {
                    MessageReceived?.Invoke(message);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to handle a message from RabbitMQ queue {QueueName}.", _queueName);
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
