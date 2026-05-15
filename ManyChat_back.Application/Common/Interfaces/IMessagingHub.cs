namespace ManyChat_back.Application.Common.Interfaces
{
    public interface IMessagingHub
    {
        Task SendMessageToAdminGroup(string senderId, string message, string pageId, DateTime timestamp);
        Task SendMessageToUser(string userId, string message, string pageId);
        Task SendMessageToPageGroup(string pageId, string message, string senderId);
    }
}
