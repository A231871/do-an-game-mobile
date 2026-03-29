using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GameApp.Core.Models
{
    public class PuzzleGameScore
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid GameScoreId { get; set; }

        [ForeignKey(nameof(GameScoreId))]
        public virtual GameScore GameScore { get; set; } = null!;

        [Required]
        [MaxLength(20)]
        public string Difficulty { get; set; } = "easy";

        [Required]
        public int GridSize { get; set; }

        [Required]
        public int Moves { get; set; }

        [Required]
        public bool IsCompleted { get; set; }

        [Required]
        public string ImageUrl { get; set; } = string.Empty;

        public DateTime PlayedAt { get; set; } = DateTime.UtcNow;
    }
}