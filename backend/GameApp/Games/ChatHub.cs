using GameApp.Core.Dtos;
using GameApp.Repositories.Interfaces;
using GameApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace GameApp.Games
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly IMessageRepository _messageRepository;
        private readonly IUserRepository _userRepository;

        public ChatHub(IMessageRepository messageRepository, IUserRepository userRepository)
        {
            _messageRepository = messageRepository;
            _userRepository = userRepository;
        }

        private Guid GetUserId()
        {
            return Guid.Parse(Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
        }

        public override async Task OnConnectedAsync()
        {
            var userId = GetUserId();
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = GetUserId();
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"user_{userId}");
            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendMessage(SendMessageDto messageDto)
        {
            var senderId = GetUserId();
            var sender = await _userRepository.GetUserById(senderId);
            var receiver = await _userRepository.GetUserById(messageDto.ReceiverId);

            if (sender == null || receiver == null)
            {
                await Clients.Caller.SendAsync("Error", "User not found");
                return;
            }

            var message = new Core.Models.Message
            {
                SenderId = senderId,
                ReceiverId = messageDto.ReceiverId,
                Content = messageDto.Content,
                SentAt = DateTime.UtcNow
            };

            await _messageRepository.AddMessage(message);

            var messageResponse = new MessageDto
            {
                Id = message.Id,
                SenderId = senderId,
                ReceiverId = messageDto.ReceiverId,
                SenderUsername = sender.Username,
                ReceiverUsername = receiver.Username,
                Content = messageDto.Content,
                SentAt = message.SentAt,
                IsRead = false
            };

            // Send to sender
            await Clients.Caller.SendAsync("ReceiveMessage", messageResponse);

            // Send to receiver
            await Clients.Group($"user_{messageDto.ReceiverId}").SendAsync("ReceiveMessage", messageResponse);
        }

        public async Task MarkAsRead(Guid messageId)
        {
            await _messageRepository.MarkAsRead(messageId);
        }

        public async Task Typing(Guid receiverId)
        {
            var senderId = GetUserId();
            var sender = await _userRepository.GetUserById(senderId);
            await Clients.Group($"user_{receiverId}").SendAsync("UserTyping", sender?.Username);
        }

        public async Task StopTyping(Guid receiverId)
        {
            var senderId = GetUserId();
            var sender = await _userRepository.GetUserById(senderId);
            await Clients.Group($"user_{receiverId}").SendAsync("UserStoppedTyping", sender?.Username);
        }
    }
}