using System.ComponentModel.DataAnnotations;

namespace GameApp.Core.Dtos
{
    public class CaroGameDto
    {
        public string GameId { get; set; } = string.Empty;
        public string[] Board { get; set; } = Array.Empty<string>();
        public string Difficulty { get; set; } = "easy";
        public bool IsGameOver { get; set; }
        public char? Winner { get; set; }
        public char CurrentPlayer { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<CaroMoveDto> MoveHistory { get; set; } = new List<CaroMoveDto>();
        public bool Success { get; set; }
    }

    public class CaroMoveDto
    {
        public string GameId { get; set; } = string.Empty;
        public int Row { get; set; }
        public int Col { get; set; }
    }

    public class CaroGameResultDto
    {
        [Required]
        public string Difficulty { get; set; } = "easy";
        public bool IsWin { get; set; }
        public int TotalMoves { get; set; }
        public int PlayerMoves { get; set; }
        public int ComputerMoves { get; set; }
        public int Mistakes { get; set; }
        public TimeSpan CompletionTime { get; set; }
        public string? GameId { get; set; }
    }
}