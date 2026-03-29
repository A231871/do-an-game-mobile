namespace GameApp.Core.Dtos
{
    public class MessageDto
    {
        public Guid Id { get; set; }
        public Guid SenderId { get; set; }
        public Guid ReceiverId { get; set; }
        public string SenderUsername { get; set; } = string.Empty;
        public string ReceiverUsername { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime SentAt { get; set; }
        public bool IsRead { get; set; }
    }

    public class SendMessageDto
    {
        public Guid ReceiverId { get; set; }
        public string Content { get; set; } = string.Empty;
    }

    public class ConversationDto
    {
        public Guid OtherUserId { get; set; }
        public string OtherUsername { get; set; } = string.Empty;
        public MessageDto LastMessage { get; set; } = new MessageDto();
        public int UnreadCount { get; set; }
    }
}