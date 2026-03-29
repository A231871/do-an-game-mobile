using GameApp.Core.Dtos;

namespace GameApp.Services.Interfaces
{
    public interface ICubicSolverService
    {
        CubicSolutionDto SolveCube(CubicStateDto state, string solutionType);
        CubicStateDto ApplyMove(CubicStateDto state, string move);
        bool ValidateCubeState(CubicStateDto state);
        CubicStateDto GenerateScrambledCube(int scrambleMoves = 20);
    }
}