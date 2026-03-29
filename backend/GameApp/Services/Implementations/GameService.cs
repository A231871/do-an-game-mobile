using GameApp.Controllers;
using GameApp.Core.Dtos;
using GameApp.Core.Models;
using GameApp.Repositories.Interfaces;
using GameApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GameApp.Services.Implementations
{
    public class GameService : IGameService
    {
        private readonly IGameRepository _gameRepository;
        private readonly IUserRepository _userRepository;

        public GameService(IGameRepository gameRepository, IUserRepository userRepository)
        {
            _gameRepository = gameRepository;
            _userRepository = userRepository;
        }

        /// <summary>
        /// A unified method to submit the result of any completed game.
        /// </summary>
        public async Task<GameResultDto> SubmitGameCompletion(Guid userId, GameCompleteRequestDto completeRequest)
        {
            // 1. Map the game-specific DTO to a universal GameScore entity
            var gameScore = MapRequestToGameScore(userId, completeRequest);

            // 2. Save the score to the database
            await _gameRepository.AddScore(gameScore);

            // In a more complex scenario, you might save puzzle-specific details here
            // if (gameScore.GameType == "Puzzle" && completeRequest.PuzzleResult != null) { ... }

            // 3. Map the saved entity back to a DTO to return to the client
            var user = await _userRepository.GetUserById(userId);
            return new GameResultDto
            {
                Id = gameScore.Id,
                UserId = userId,
                Username = user?.Username ?? "Unknown",
                GameType = gameScore.GameType,
                Score = gameScore.Score,
                Level = gameScore.Level,
                Mistakes = gameScore.Mistakes,
                CompletionTime = gameScore.CompletionTime,
                PlayedAt = gameScore.PlayedAt
            };
        }

        public async Task<List<GameResultDto>> GetUserScores(Guid userId, string? gameType = null)
        {
            var scores = await _gameRepository.GetUserScores(userId, gameType);
            return scores.Select(score => new GameResultDto
            {
                Id = score.Id,
                UserId = score.UserId,
                Username = score.User?.Username ?? "Unknown",
                GameType = score.GameType,
                Score = score.Score,
                Level = score.Level,
                Mistakes = score.Mistakes,
                CompletionTime = score.CompletionTime,
                PlayedAt = score.PlayedAt
            }).ToList();
        }

        public async Task<List<LeaderboardEntryDto>> GetGameLeaderboard(string gameType, int top = 10)
        {
            var scores = await _gameRepository.GetLeaderboard(gameType, top);
            return scores.Select((score, index) => new LeaderboardEntryDto
            {
                Rank = index + 1,
                UserId = score.UserId,
                Username = score.User?.Username ?? "Unknown",
                TotalScore = score.Score, // For a specific game, TotalScore is just the best score
                GamesPlayed = 1, // This is simplified; a real implementation would count games per user
                AverageCompletionTime = score.CompletionTime
            }).ToList();
        }

        public async Task<List<LeaderboardEntryDto>> GetGlobalLeaderboard(int top = 10)
        {
            var userAggregates = await _gameRepository.GetGlobalLeaderboard(top);
            return userAggregates.Select((agg, index) => new LeaderboardEntryDto
            {
                Rank = index + 1,
                UserId = agg.UserId,
                Username = agg.User?.Username ?? "Unknown",
                TotalScore = agg.Score, // The repository already calculated the sum
                GamesPlayed = 0, // This would require a more complex query to be accurate
                AverageCompletionTime = TimeSpan.Zero
            }).ToList();
        }


        #region Private Helper Methods

        /// <summary>
        /// Maps a request from any game type into a standardized GameScore entity.
        /// </summary>
        private GameScore MapRequestToGameScore(Guid userId, GameCompleteRequestDto request)
        {
            var score = new GameScore { UserId = userId, GameType = request.GameType, PlayedAt = DateTime.UtcNow };

            switch (request.GameType.ToLower())
            {
                case "caro":
                    if (request.CaroResult == null) throw new ArgumentException("CaroResult is required for Caro game.");
                    score.Score = CalculateCaroScore(request.CaroResult);
                    score.Level = MapDifficultyToLevel(request.CaroResult.Difficulty);
                    score.CompletionTime = request.CaroResult.CompletionTime;
                    score.Mistakes = request.CaroResult.Mistakes;
                    break;

                case "puzzle":
                    if (request.PuzzleResult == null) throw new ArgumentException("PuzzleResult is required for Puzzle game.");
                    score.Score = CalculatePuzzleScore(request.PuzzleResult);
                    score.Level = MapDifficultyToLevel(request.PuzzleResult.Difficulty);
                    score.CompletionTime = TimeSpan.FromSeconds(request.PuzzleResult.DurationSeconds);
                    score.Mistakes = 0; // Puzzle game has no "mistakes" in this context
                    break;

                case "tetris":
                    if (request.TetrisResult == null) throw new ArgumentException("TetrisResult is required for Tetris game.");
                    score.Score = request.TetrisResult.FinalScore;
                    score.Level = request.TetrisResult.FinalLevel;
                    score.CompletionTime = TimeSpan.FromSeconds(request.TetrisResult.DurationSeconds);
                    score.Mistakes = 0; // Tetris has no "mistakes"
                    break;

                case "cubicsolver":
                    if (request.CubicResult == null) throw new ArgumentException("CubicResult is required for CubicSolver game.");
                    score.Score = CalculateCubicScore(request.CubicResult);
                    score.Level = request.CubicResult.Difficulty;
                    score.CompletionTime = TimeSpan.FromSeconds(request.CubicResult.SolveTimeSeconds);
                    score.Mistakes = request.CubicResult.Mistakes;
                    break;

                default:
                    throw new ArgumentException($"Unsupported game type: {request.GameType}");
            }
            return score;
        }

        // Scoring Logic for each game
        private int CalculateCaroScore(CaroGameResultDto result)
        {
            var baseScore = result.IsWin ? 1000 : 100;
            var difficultyBonus = MapDifficultyToLevel(result.Difficulty) * 150;
            var timeBonus = Math.Max(0, 500 - (int)result.CompletionTime.TotalSeconds * 2);
            var movePenalty = result.PlayerMoves * 5;
            return Math.Max(50, baseScore + difficultyBonus + timeBonus - movePenalty);
        }

        private int CalculatePuzzleScore(PuzzleCompleteRequestDto result)
        {
            if (!result.IsCompleted) return 10;
            int difficultyMultiplier = MapDifficultyToLevel(result.Difficulty);
            int baseScore = 1500 * difficultyMultiplier;
            int penalty = (result.Moves * difficultyMultiplier) + (result.DurationSeconds * 2);
            return Math.Max(100, baseScore - penalty);
        }

        private int CalculateCubicScore(CubicCompleteDto request)
        {
            int baseScore = 1000;
            int timeBonus = Math.Max(0, 300 - request.SolveTimeSeconds);
            int moveBonus = Math.Max(0, (100 - request.MoveCount) * 5);
            int difficultyBonus = request.Difficulty * 100;
            int mistakePenalty = request.Mistakes * 75;
            return Math.Max(50, baseScore + timeBonus + moveBonus + difficultyBonus - mistakePenalty);
        }

        private int MapDifficultyToLevel(string difficulty)
        {
            return difficulty.ToLower() switch
            {
                "easy" => 1,
                "medium" => 2,
                "hard" => 3,
                _ => 1
            };
        }

        #endregion
    }
}