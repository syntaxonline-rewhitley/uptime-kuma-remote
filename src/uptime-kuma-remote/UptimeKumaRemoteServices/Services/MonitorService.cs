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
        return _serviceProvider.GetKeyedService<IMonitorExecutor>(monitorType) ?? throw new NotImplementedException($"Monitor type '{monitorType}' is not supported.");
    }

}
