using GameApp.Core.Models;

namespace GameApp.Repositories.Interfaces
{
    public interface IFriendshipRepository
    {
        Task<Friendship?> GetFriendshipById(Guid id);
        Task<Friendship?> GetFriendship(Guid requesterId, Guid receiverId);
        Task<List<Friendship>> GetFriendRequests(Guid userId);
        Task<List<Friendship>> GetFriends(Guid userId);
        Task<List<Friendship>> GetPendingRequests(Guid userId); 
        Task AddFriendship(Friendship friendship);
        Task UpdateFriendship(Friendship friendship);
        Task<bool> FriendshipExists(Guid requesterId, Guid receiverId);
        Task<bool> DeleteFriendship(Guid id);
    }
}