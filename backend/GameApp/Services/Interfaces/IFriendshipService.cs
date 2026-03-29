using GameApp.Core.Dtos;

namespace GameApp.Services.Interfaces
{
    public interface IFriendshipService
    {
        Task<FriendshipDto?> SendFriendRequest(Guid requesterId, CreateFriendshipDto dto);
        Task<FriendshipDto?> RespondToFriendRequest(Guid userId, Guid friendshipId, UpdateFriendshipDto dto);
        Task<List<FriendshipDto>> GetFriendRequests(Guid userId);
        Task<List<FriendshipDto>> GetFriends(Guid userId);
        Task<bool> RemoveFriend(Guid userId, Guid friendshipId);
    }
}