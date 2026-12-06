using Microsoft.AspNetCore.SignalR;

namespace UptimeKumaRemoteServices.Messaging
{
    // One-way push only (server -> clients); the dashboard UI doesn't call back into the hub.
    public class DashboardHub : Hub
    {
    }
}
