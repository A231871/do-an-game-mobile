using GameApp.Core.Models;
using GameApp.Core.Dtos;
using GameApp.Repositories.Interfaces;
using GameApp.Services.Interfaces;

namespace GameApp.Services.Implementations
{
    public class FriendshipService : IFriendshipService
    {
        private readonly IFriendshipRepository _friendshipRepository;
        private readonly IUserRepository _userRepository;

        public FriendshipService(IFriendshipRepository friendshipRepository, IUserRepository userRepository)
        {
            _friendshipRepository = friendshipRepository;
            _userRepository = userRepository;
        }

        public async Task<FriendshipDto?> SendFriendRequest(Guid requesterId, CreateFriendshipDto dto)
        {
            var receiver = await _userRepository.GetUserByUsername(dto.ReceiverUsername);
            if (receiver == null || receiver.Id == requesterId)
                return null;

            // Check if friendship already exists
            var existingFriendship = await _friendshipRepository.GetFriendship(requesterId, receiver.Id);
            if (existingFriendship != null)
                return null;

            var friendship = new Friendship
            {
                RequesterId = requesterId,
                ReceiverId = receiver.Id,
                Status = "Pending",
                RequestedAt = DateTime.UtcNow
            };

            await _friendshipRepository.AddFriendship(friendship);

            return new FriendshipDto
            {
                Id = friendship.Id,
                RequesterId = friendship.RequesterId,
                ReceiverId = friendship.ReceiverId,
                RequesterUsername = (await _userRepository.GetUserById(requesterId))?.Username ?? "Unknown",
                ReceiverUsername = receiver.Username,
                Status = friendship.Status,
                RequestedAt = friendship.RequestedAt
            };
        }

        public async Task<FriendshipDto?> RespondToFriendRequest(Guid userId, Guid friendshipId, UpdateFriendshipDto dto)
        {
            var friendship = await _friendshipRepository.GetFriendshipById(friendshipId);
            if (friendship == null || friendship.ReceiverId != userId || friendship.Status != "Pending")
                return null;

            friendship.Status = dto.Status;
            friendship.RespondedAt = DateTime.UtcNow;

            await _friendshipRepository.UpdateFriendship(friendship);

            return new FriendshipDto
            {
                Id = friendship.Id,
                RequesterId = friendship.RequesterId,
                ReceiverId = friendship.ReceiverId,
                RequesterUsername = friendship.Requester.Username,
                ReceiverUsername = friendship.Receiver.Username,
                Status = friendship.Status,
                RequestedAt = friendship.RequestedAt
            };
        }

        public async Task<List<FriendshipDto>> GetFriendRequests(Guid userId)
        {
            var requests = await _friendshipRepository.GetFriendRequests(userId);
            return requests.Select(f => new FriendshipDto
            {
                Id = f.Id,
                RequesterId = f.RequesterId,
                ReceiverId = f.ReceiverId,
                RequesterUsername = f.Requester.Username,
                ReceiverUsername = f.Receiver.Username,
                Status = f.Status,
                RequestedAt = f.RequestedAt
            }).ToList();
        }

        public async Task<List<FriendshipDto>> GetFriends(Guid userId)
        {
            var friends = await _friendshipRepository.GetFriends(userId);
            return friends.Select(f => new FriendshipDto
            {
                Id = f.Id,
                RequesterId = f.RequesterId,
                ReceiverId = f.ReceiverId,
                RequesterUsername = f.Requester.Username,
                ReceiverUsername = f.Receiver.Username,
                Status = f.Status,
                RequestedAt = f.RequestedAt
            }).ToList();
        }

        public async Task<bool> RemoveFriend(Guid userId, Guid friendshipId)
        {
            var friendship = await _friendshipRepository.GetFriendshipById(friendshipId);
            if (friendship == null ||
                (friendship.RequesterId != userId && friendship.ReceiverId != userId) ||
                friendship.Status != "Accepted")
                return false;

            return await _friendshipRepository.DeleteFriendship(friendshipId);
        }
    }
}