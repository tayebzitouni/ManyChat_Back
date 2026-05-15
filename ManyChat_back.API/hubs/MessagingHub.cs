using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ManyChat_back.API.hubs
{
    [Authorize]
    public class MessagingHub : Hub
    {
        public async Task JoinPageGroup(string pageId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Page_{pageId}");
        }

        public async Task LeavePageGroup(string pageId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Page_{pageId}");
        }

        public async Task SendMessageToUser(string userId, string message, string pageId)
        {
            await Clients.User(userId).SendAsync("ReceiveMessage", message, pageId);
        }

        public async Task SendMessageToPageGroup(string pageId, string message, string senderId)
        {
            await Clients.Group($"Page_{pageId}").SendAsync("ReceiveMessage", message, senderId);
        }

        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
    }
}
