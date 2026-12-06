using RabbitMQ.Client;

namespace UptimeKumaRemoteServices.Messaging
{
    // Shared by RabbitMqPublisher<T> and RabbitMqListener<T> so connection settings (and the
    // short timeout that keeps a down broker from hanging either side) live in one place.
    internal static class RabbitMqConnectionFactory
    {
        public static ConnectionFactory Create(IConfiguration configuration) => new()
        {
            HostName = configuration.GetValue("RabbitMq:Host", "localhost")!,
            Port = configuration.GetValue("RabbitMq:Port", 5672),
            UserName = configuration.GetValue("RabbitMq:Username", "guest")!,
            Password = configuration.GetValue("RabbitMq:Password", "guest")!,
            RequestedConnectionTimeout = TimeSpan.FromSeconds(2),
        };
    }
}
