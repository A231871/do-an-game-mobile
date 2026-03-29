using Microsoft.EntityFrameworkCore;
using GameApp.Data;
using GameApp.Core.Models;
using GameApp.Repositories.Interfaces;

namespace GameApp.Repositories.Implementations
{
    public class FriendshipRepository : IFriendshipRepository
    {
        private readonly GameAppDbContext _context;

        public FriendshipRepository(GameAppDbContext context)
        {
            _context = context;
        }

        public async Task<Friendship?> GetFriendshipById(Guid id)
        {
            return await _context.Friendships
                .Include(f => f.Requester)
                .Include(f => f.Receiver)
                .FirstOrDefaultAsync(f => f.Id == id);
        }
        public async Task<Friendship?> GetFriendship(Guid requesterId, Guid receiverId)
        {
            return await _context.Friendships
                .Include(f => f.Requester)
                .Include(f => f.Receiver)
                .FirstOrDefaultAsync(f =>
                    (f.RequesterId == requesterId && f.ReceiverId == receiverId) ||
                    (f.RequesterId == receiverId && f.ReceiverId == requesterId));
        }
        public async Task<List<Friendship>> GetFriendRequests(Guid userId)
        {
            return await _context.Friendships
                .Include(f => f.Requester)
                .Include(f => f.Receiver)
                .Where(f => f.ReceiverId == userId && f.Status == "Pending")
                .OrderByDescending(f => f.RequestedAt)
                .ToListAsync();
        }

        public async Task<List<Friendship>> GetFriends(Guid userId)
        {
            return await _context.Friendships
                .Include(f => f.Requester)
                .Include(f => f.Receiver)
                .Where(f => (f.RequesterId == userId || f.ReceiverId == userId) && f.Status == "Accepted")
                .OrderByDescending(f => f.RespondedAt)
                .ToListAsync();
        }
        public async Task<List<Friendship>> GetPendingRequests(Guid userId)
        {
            return await _context.Friendships
                .Include(f => f.Requester)
                .Include(f => f.Receiver)
                .Where(f => f.RequesterId == userId && f.Status == "Pending")
                .OrderByDescending(f => f.RequestedAt)
                .ToListAsync();
        }
        public async Task AddFriendship(Friendship friendship)
        {
            await _context.Friendships.AddAsync(friendship);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateFriendship(Friendship friendship)
        {
            _context.Friendships.Update(friendship);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> FriendshipExists(Guid requesterId, Guid receiverId)
        {
            return await _context.Friendships
                .AnyAsync(f =>
                    (f.RequesterId == requesterId && f.ReceiverId == receiverId) ||
                    (f.RequesterId == receiverId && f.ReceiverId == requesterId));
        }
        public async Task<bool> DeleteFriendship(Guid id)
        {
            var friendship = await GetFriendshipById(id);
            if (friendship == null) return false;

            _context.Friendships.Remove(friendship);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}