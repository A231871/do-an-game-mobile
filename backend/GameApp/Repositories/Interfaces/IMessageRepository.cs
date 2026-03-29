using GameApp.Core.Models;

namespace GameApp.Repositories.Interfaces
{
    public interface IMessageRepository
    {
        Task<Message?> GetMessageById(Guid id);
        Task<List<Message>> GetConversation(Guid user1Id, Guid user2Id, int page = 1, int pageSize = 50);
        Task<List<User>> GetUserConversations(Guid userId);
        Task AddMessage(Message message);
        Task MarkAsRead(Guid messageId);
        Task<int> GetUnreadCount(Guid userId);
    }
}