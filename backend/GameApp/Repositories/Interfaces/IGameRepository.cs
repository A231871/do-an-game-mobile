using GameApp.Core.Models;

namespace GameApp.Repositories.Interfaces
{
    public interface IGameRepository
    {
        Task<GameScore?> GetScoreById(Guid id);
        Task<List<GameScore>> GetUserScores(Guid userId, string? gameType = null);
        Task<List<GameScore>> GetLeaderboard(string gameType, int top = 10);
        Task<List<GameScore>> GetGlobalLeaderboard(int top = 10);
        Task AddScore(GameScore score);
    }
}