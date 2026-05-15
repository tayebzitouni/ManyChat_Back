using ManyChat_back.API.hubs;
using ManyChat_back.Application.Common.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace ManyChat_back.API.Services
{
    public class MessagingHubService : IMessagingHub
    {
        private readonly IHubContext<MessagingHub> _hubContext;

        public MessagingHubService(IHubContext<MessagingHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task SendMessageToAdminGroup(
            string senderId,
            string message,
            string pageId,
            DateTime timestamp
        )
        {
            await _hubContext
                .Clients.Group("Admin")
                .SendAsync("ReceiveMessage", senderId, message, pageId, timestamp);
        }

        public async Task SendMessageToUser(string userId, string message, string pageId)
        {
            await _hubContext.Clients.User(userId).SendAsync("ReceiveMessage", message, pageId);
        }

        public async Task SendMessageToPageGroup(string pageId, string message, string senderId)
        {
            await _hubContext
                .Clients.Group($"Page_{pageId}")
                .SendAsync("ReceiveMessage", message, senderId);
        }
    }
}
