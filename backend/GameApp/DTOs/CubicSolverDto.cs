namespace GameApp.Core.Dtos
{
    public class CubicStateDto
    {
        public string Id { get; set; } = string.Empty;
        public List<List<string>> FrontFace { get; set; } = new();
        public List<List<string>> BackFace { get; set; } = new();
        public List<List<string>> LeftFace { get; set; } = new();
        public List<List<string>> RightFace { get; set; } = new();
        public List<List<string>> TopFace { get; set; } = new();
        public List<List<string>> BottomFace { get; set; } = new();
    }

    public class CubicSolutionDto
    {
        public string SolutionType { get; set; } = string.Empty;
        public List<CubicMoveDto> Moves { get; set; } = new();
        public int MoveCount { get; set; }
        public int EstimatedSeconds { get; set; }
        public string Notation { get; set; } = string.Empty;
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class CubicMoveDto
    {
        public string Move { get; set; } = string.Empty;
        public bool IsPrime { get; set; }
        public bool IsDouble { get; set; }
        public string Description { get; set; } = string.Empty;
        public int StepNumber { get; set; }
    }

    public class SolveCubicRequestDto
    {
        public CubicStateDto CurrentState { get; set; } = new();
        public string SolutionType { get; set; } = "optimal";
    }
}