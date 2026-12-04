using UptimeKumaRemoteServices.Common;
using UptimeKumaRemoteServices.MonitorExecutors;

namespace UptimeKumaRemoteServices.Services;
public class ExecutionFactory
{
    readonly IServiceProvider _serviceProvider;
    public ExecutionFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }
    public IMonitorExecutor CreateExecutor(string monitorType)
    {
        return monitorType switch
        {
            "ping" => _serviceProvider.GetKeyedService<IMonitorExecutor>("ping") ?? throw new InvalidOperationException("PingMonitorExecutor not registered."),
            _ => throw new NotImplementedException($"Monitor type '{monitorType}' is not supported.")
        };
    }

}
