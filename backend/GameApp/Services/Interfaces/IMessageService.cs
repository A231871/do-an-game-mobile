using GameApp.Core.Dtos;

namespace GameApp.Services.Interfaces
{
    public interface IMessageService
    {
        Task<MessageDto?> SendMessage(Guid senderId, SendMessageDto dto);
        Task<List<MessageDto>> GetConversation(Guid user1Id, Guid user2Id, int page = 1, int pageSize = 50);
        Task<List<ConversationDto>> GetConversations(Guid userId);
    }
}