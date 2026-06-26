using Microsoft.AspNetCore.SignalR;
using AquaFarmApi.Hubs;

namespace AquaFarmApi.Services
{
    public class NotificationService
    {
        private readonly IHubContext<NotificationHub> _hub;

        public NotificationService(IHubContext<NotificationHub> hub)
        {
            _hub = hub;
        }

        public async Task SendToUser(string userId, string type, string title, string message)
        {
            await _hub.Clients.Group($"user_{userId}").SendAsync("ReceiveNotification", new
            {
                type,
                title,
                message,
                time = DateTime.Now.ToString("hh:mm tt")
            });
        }
    }
}