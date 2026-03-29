using Microsoft.EntityFrameworkCore;
using GameApp.Data;
using GameApp.Core.Models;
using GameApp.Repositories.Interfaces;

namespace GameApp.Repositories.Implementations
{
    public class MessageRepository : IMessageRepository
    {
        private readonly GameAppDbContext _context;

        public MessageRepository(GameAppDbContext context)
        {
            _context = context;
        }

        public async Task<Message?> GetMessageById(Guid id)
        {
            return await _context.Messages.FindAsync(id);
        }

        public async Task<List<Message>> GetConversation(Guid user1Id, Guid user2Id, int page = 1, int pageSize = 50)
        {
            return await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Where(m => (m.SenderId == user1Id && m.ReceiverId == user2Id) || (m.SenderId == user2Id && m.ReceiverId == user1Id))
                .OrderByDescending(m => m.SentAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<List<User>> GetUserConversations(Guid userId)
        {
            var userIds = await _context.Messages
                .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                .Select(m => m.SenderId == userId ? m.ReceiverId : m.SenderId)
                .Distinct()
                .ToListAsync();

            return await _context.Users.Where(u => userIds.Contains(u.Id)).ToListAsync();
        }

        public async Task AddMessage(Message message)
        {
            await _context.Messages.AddAsync(message);
            await _context.SaveChangesAsync();
        }

        public async Task MarkAsRead(Guid messageId)
        {
            var message = await GetMessageById(messageId);
            if (message != null)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetUnreadCount(Guid userId)
        {
            return await _context.Messages.CountAsync(m => m.ReceiverId == userId && !m.IsRead);
        }
    }
}