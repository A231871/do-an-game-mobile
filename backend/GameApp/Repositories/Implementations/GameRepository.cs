using Microsoft.EntityFrameworkCore;
using GameApp.Data;
using GameApp.Core.Models;
using GameApp.Repositories.Interfaces;

namespace GameApp.Repositories.Implementations
{
    public class GameRepository : IGameRepository
    {
        private readonly GameAppDbContext _context;

        public GameRepository(GameAppDbContext context)
        {
            _context = context;
        }

        public async Task<GameScore?> GetScoreById(Guid id)
        {
            return await _context.GameScores
                .Include(gs => gs.User)
                .FirstOrDefaultAsync(gs => gs.Id == id);
        }

        public async Task<List<GameScore>> GetUserScores(Guid userId, string? gameType = null)
        {
            var query = _context.GameScores
                .AsNoTracking()
                .Include(gs => gs.User)
                .Where(gs => gs.UserId == userId);

            if (!string.IsNullOrEmpty(gameType))
            {
                query = query.Where(gs => gs.GameType == gameType);
            }

            return await query.OrderByDescending(gs => gs.PlayedAt).ToListAsync();
        }

        public async Task<List<GameScore>> GetLeaderboard(string gameType, int top = 10)
        {
            return await _context.GameScores
                .AsNoTracking()
                .Include(gs => gs.User)
                .Where(gs => gs.GameType == gameType)
                .OrderByDescending(gs => gs.Score)
                .Take(top)
                .ToListAsync();
        }

        public async Task<List<GameScore>> GetGlobalLeaderboard(int top = 10)
        {
            var userTotalScores = await _context.GameScores
                .GroupBy(gs => gs.UserId)
                .Select(g => new
                {
                    UserId = g.Key,
                    TotalScore = g.Sum(s => s.Score)
                })
                .OrderByDescending(x => x.TotalScore)
                .Take(top)
                .ToListAsync();

            var userIds = userTotalScores.Select(x => x.UserId).ToList();
            var users = await _context.Users.Where(u => userIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id);

            var result = userTotalScores.Select(stat => new GameScore
            {
                UserId = stat.UserId,
                User = users.ContainsKey(stat.UserId) ? users[stat.UserId] : null,
                Score = stat.TotalScore,
                GameType = "Global"
            }).ToList();

            return result;
        }

        public async Task AddScore(GameScore score)
        {
            await _context.GameScores.AddAsync(score);
            await _context.SaveChangesAsync();
        }
    }
}