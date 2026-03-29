using GameApp.Core.Dtos;

namespace GameApp.Services.Interfaces
{
    public interface IPuzzleService
    {
        PuzzleStartResponseDto StartNewGame(PuzzleStartRequestDto request, Guid userId);
    }
}