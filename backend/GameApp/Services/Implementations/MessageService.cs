using GameApp.Core.Models;
using GameApp.Core.Dtos;
using GameApp.Repositories.Interfaces;
using GameApp.Services.Interfaces;

namespace GameApp.Services.Implementations
{
    public class MessageService : IMessageService
    {
        private readonly IMessageRepository _messageRepository;
        private readonly IUserRepository _userRepository;

        public MessageService(IMessageRepository messageRepository, IUserRepository userRepository)
        {
            _messageRepository = messageRepository;
            _userRepository = userRepository;
        }

        public async Task<MessageDto?> SendMessage(Guid senderId, SendMessageDto dto)
        {
            var receiver = await _userRepository.GetUserById(dto.ReceiverId);
            if (receiver == null) return null;

            var message = new Message
            {
                SenderId = senderId,
                ReceiverId = dto.ReceiverId,
                Content = dto.Content,
                SentAt = DateTime.UtcNow,
                IsRead = false
            };

            await _messageRepository.AddMessage(message);

            var sender = await _userRepository.GetUserById(senderId);
            return new MessageDto
            {
                Id = message.Id,
                SenderId = senderId,
                ReceiverId = dto.ReceiverId,
                SenderUsername = sender?.Username ?? "Unknown",
                ReceiverUsername = receiver.Username,
                Content = message.Content,
                SentAt = message.SentAt,
                IsRead = message.IsRead
            };
        }

        public async Task<List<MessageDto>> GetConversation(Guid user1Id, Guid user2Id, int page = 1, int pageSize = 50)
        {
            var messages = await _messageRepository.GetConversation(user1Id, user2Id, page, pageSize);
            return messages.Select(m => new MessageDto
            {
                Id = m.Id,
                SenderId = m.SenderId,
                ReceiverId = m.ReceiverId,
                SenderUsername = m.Sender.Username,
                ReceiverUsername = m.Receiver.Username,
                Content = m.Content,
                SentAt = m.SentAt,
                IsRead = m.IsRead
            }).ToList();
        }

        public async Task<List<ConversationDto>> GetConversations(Guid userId)
        {
            var conversations = new List<ConversationDto>();
            var conversationUsers = await _messageRepository.GetUserConversations(userId);

            foreach (var user in conversationUsers)
            {
                var messages = await _messageRepository.GetConversation(userId, user.Id, 1, 1);
                var lastMessage = messages.OrderByDescending(m => m.SentAt).FirstOrDefault();
                var unreadCount = await _messageRepository.GetUnreadCount(userId);

                if (lastMessage != null)
                {
                    conversations.Add(new ConversationDto
                    {
                        OtherUserId = user.Id,
                        OtherUsername = user.Username,
                        LastMessage = new MessageDto
                        {
                            Id = lastMessage.Id,
                            SenderId = lastMessage.SenderId,
                            ReceiverId = lastMessage.ReceiverId,
                            SenderUsername = lastMessage.Sender.Username,
                            ReceiverUsername = lastMessage.Receiver.Username,
                            Content = lastMessage.Content,
                            SentAt = lastMessage.SentAt,
                            IsRead = lastMessage.IsRead
                        },
                        UnreadCount = unreadCount
                    });
                }
            }

            return conversations.OrderByDescending(c => c.LastMessage.SentAt).ToList();
        }

        public async Task<bool> MarkAsRead(Guid userId, Guid messageId)
        {
            var message = await _messageRepository.GetMessageById(messageId);
            if (message == null || message.ReceiverId != userId) return false;

            await _messageRepository.MarkAsRead(messageId);
            return true;
        }

        public async Task<int> GetUnreadCount(Guid userId)
        {
            return await _messageRepository.GetUnreadCount(userId);
        }
    }
}