namespace GameApp.Core.Models
{
    public class Friendship
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid RequesterId { get; set; }
        public Guid ReceiverId { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Accepted, Rejected
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public DateTime? RespondedAt { get; set; }

        public virtual User Requester { get; set; } = null!;
        public virtual User Receiver { get; set; } = null!;
    }
}