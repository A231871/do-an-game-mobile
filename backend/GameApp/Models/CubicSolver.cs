namespace GameApp.Core.Models
{
    public class CubicState
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string[,] FrontFace { get; set; } = new string[3, 3];
        public string[,] BackFace { get; set; } = new string[3, 3];
        public string[,] LeftFace { get; set; } = new string[3, 3];
        public string[,] RightFace { get; set; } = new string[3, 3];
        public string[,] TopFace { get; set; } = new string[3, 3];
        public string[,] BottomFace { get; set; } = new string[3, 3];

        public bool IsSolved()
        {
            return IsFaceSolved(FrontFace) && IsFaceSolved(BackFace) &&
                   IsFaceSolved(LeftFace) && IsFaceSolved(RightFace) &&
                   IsFaceSolved(TopFace) && IsFaceSolved(BottomFace);
        }

        private bool IsFaceSolved(string[,] face)
        {
            string color = face[1, 1]; // Center color
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (face[i, j] != color) return false;
                }
            }
            return true;
        }
    }

    public class CubicSolution
    {
        public string SolutionType { get; set; } // "optimal" or "ergonomic"
        public List<string> Moves { get; set; } = new List<string>();
        public int MoveCount { get; set; }
        public TimeSpan EstimatedTime { get; set; }
        public string Notation { get; set; } = string.Empty;
    }
}   