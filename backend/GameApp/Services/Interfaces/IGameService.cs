using GameApp.Core.Dtos;

namespace GameApp.Services.Interfaces
{
    public interface IGameService
    {
        Task<GameResultDto> SubmitGameCompletion(Guid userId, GameCompleteRequestDto completeRequest);
        Task<List<GameResultDto>> GetUserScores(Guid userId, string? gameType = null);
        Task<List<LeaderboardEntryDto>> GetGameLeaderboard(string gameType, int top = 10);
        Task<List<LeaderboardEntryDto>> GetGlobalLeaderboard(int top = 10);
    }
}