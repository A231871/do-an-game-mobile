namespace GameApp.Core.Models
{
    public class GameScore
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public string GameType { get; set; } = string.Empty; // e.g., "Caro", "CubicSolver", "Puzzle", "Tetris"
        public int Score { get; set; }
        public int Level { get; set; } = 1;
        public int Mistakes { get; set; }
        public TimeSpan CompletionTime { get; set; }
        public DateTime PlayedAt { get; set; } = DateTime.UtcNow;

        // Navigation property to User
        public virtual User User { get; set; } = null!;

        // Navigation property for Puzzle game specific details
        public virtual PuzzleGameScore? PuzzleDetails { get; set; }
    }
}