using System.ComponentModel.DataAnnotations;

namespace GameApp.Core.Dtos
{
    public class TetrisResultDto
    {
        [Required]
        public int FinalScore { get; set; }

        [Required]
        public int FinalLevel { get; set; }

        [Required]
        public int LinesCleared { get; set; }

        [Required]
        public int DurationSeconds { get; set; }
    }
}