using GameApp.Controllers;
using System.ComponentModel.DataAnnotations;

namespace GameApp.Core.Dtos
{
    // General DTO for submitting any game score
    public class GameScoreDto
    {
        [Required]
        public string GameType { get; set; } = string.Empty;
        public int Score { get; set; }
        public int Level { get; set; } = 1;
        public int Mistakes { get; set; }
        public TimeSpan CompletionTime { get; set; }
    }

    // DTO for returning a game result after it has been saved
    public class GameResultDto : GameScoreDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public DateTime PlayedAt { get; set; }
    }

    // DTO for leaderboard entries
    public class LeaderboardEntryDto
    {
        public int Rank { get; set; }
        public Guid UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public int TotalScore { get; set; }
        public int GamesPlayed { get; set; }
        public TimeSpan AverageCompletionTime { get; set; }
    }

    // Main DTO for submitting a completed game session
    public class GameCompleteRequestDto
    {
        [Required]
        public string GameType { get; set; } = string.Empty;

        // Specific result objects for each game
        public CaroGameResultDto? CaroResult { get; set; }
        public PuzzleCompleteRequestDto? PuzzleResult { get; set; }
        public TetrisResultDto? TetrisResult { get; set; }
        public CubicCompleteDto? CubicResult { get; set; }
    }
}