using System.ComponentModel.DataAnnotations;

namespace GameApp.Core.Dtos
{
    public class PuzzleStartRequestDto
    {
        [Required]
        public string Difficulty { get; set; } = "easy";

        [Required]
        public string ImageUrl { get; set; } = string.Empty;
    }

    public class PuzzleStartResponseDto
    {
        public string GameId { get; set; } = string.Empty;
        public string Difficulty { get; set; } = "easy";
        public int GridSize { get; set; }
    }

    public class PuzzleCompleteRequestDto
    {
        [Required]
        public string GameId { get; set; } = string.Empty;

        [Required]
        public string Difficulty { get; set; } = "easy";

        [Required]
        public int GridSize { get; set; }

        [Required]
        public int Moves { get; set; }

        [Required]
        public int DurationSeconds { get; set; }

        [Required]
        public string ImageUrl { get; set; } = string.Empty;

        public bool IsCompleted { get; set; } = false;
    }
}