using Microsoft.AspNetCore.Mvc;
using UptimeKumaRemoteServices.Abstractions;
using UptimeKumaRemoteServices.Commands;
using UptimeKumaRemoteServices.Repository;

namespace UptimeKumaRemoteServices.UnitOfWork
{
    public class MonitorUnitOfWork
    {
        private readonly ICommandHandler<ExecuteMonitorCommand, ExecuteMonitorResult> _executeMonitorCommandHandler;
        private readonly MonitorRepository _monitorRepository;

        public MonitorUnitOfWork(ICommandHandler<ExecuteMonitorCommand, ExecuteMonitorResult> executeMonitorCommandHandler,  MonitorRepository monitorRepository)
        {
            _executeMonitorCommandHandler = executeMonitorCommandHandler;
            _monitorRepository = monitorRepository;
        }
        public async Task<MonitorDefinition> CreateMonitorAsync(MonitorDefinition monitorDefinition)
        {
            var result = await _monitorRepository.CreateAsync(new MonitorDefinition
            {
                MonitorType = monitorDefinition.MonitorType,
                NotificationUrl = monitorDefinition.NotificationUrl,
                Configuration = monitorDefinition.Configuration
            });
            return result;
        }
        public async Task<MonitorDefinition?> UpdateMonitoryAsync(int id, MonitorDefinition monitorDefinition)
        {
            var result = await _monitorRepository.UpdateAsync(id, new MonitorDefinition
            {
                MonitorType = monitorDefinition.MonitorType,
                NotificationUrl = monitorDefinition.NotificationUrl,
                Configuration = monitorDefinition.Configuration
            });
            return result;
        }
        public async Task<MonitorDefinition?> GetMonitorAsync(int id)
        {
            return await _monitorRepository.GetAsync(id);
        }
        public async Task<bool> DeleteMonitorAsync(int id)
        {
            var result = await _monitorRepository.DeleteAsync(id);
            return result;
        }



        public async Task<ExecuteMonitorResult> ExecuteMonitorCommandAsync(int id)
        {
            var command = new ExecuteMonitorCommand
            {
                MonitorId = id
            };
            var result = await _executeMonitorCommandHandler.HandleAsync(command);
            return result;
        }

    }
}
