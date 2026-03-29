namespace GameApp.Core.Dtos
{
    public class FriendshipDto
    {
        public Guid Id { get; set; }
        public Guid RequesterId { get; set; }
        public Guid ReceiverId { get; set; }
        public string RequesterUsername { get; set; } = string.Empty;
        public string ReceiverUsername { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime RequestedAt { get; set; }
    }

    public class CreateFriendshipDto
    {
        public string ReceiverUsername { get; set; } = string.Empty;
    }

    public class UpdateFriendshipDto
    {
        public string Status { get; set; } = string.Empty; // "Accepted" or "Rejected"
    }
}