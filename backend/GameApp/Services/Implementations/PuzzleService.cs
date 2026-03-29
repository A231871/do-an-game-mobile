using GameApp.Core.Dtos;
using GameApp.Core.Models;
using GameApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameApp.Services.Implementations
{
    public class PuzzleService : IPuzzleService
    {
        // In-memory store for active games. In a production scenario, you might use a distributed cache like Redis.
        private static readonly Dictionary<string, PuzzleGameState> _activeGames = new Dictionary<string, PuzzleGameState>();
        private static readonly object _lock = new object();

        public PuzzleStartResponseDto StartNewGame(PuzzleStartRequestDto request, Guid userId)
        {
            var gridSize = request.Difficulty.ToLower() switch
            {
                "easy" => 3,
                "medium" => 4,
                "hard" => 5,
                _ => 3
            };

            var gameId = Guid.NewGuid().ToString();

            var state = new PuzzleGameState
            {
                GameId = gameId,
                UserId = userId,
                Difficulty = request.Difficulty,
                ImageUrl = request.ImageUrl,
                GridSize = gridSize,
            };

            lock (_lock)
            {
                // Clean up any previous games by the same user to save memory
                var oldGame = _activeGames.FirstOrDefault(g => g.Value.UserId == userId);
                if (!string.IsNullOrEmpty(oldGame.Key))
                {
                    _activeGames.Remove(oldGame.Key);
                }
                _activeGames[gameId] = state;
            }

            return new PuzzleStartResponseDto
            {
                GameId = gameId,
                Difficulty = request.Difficulty,
                GridSize = gridSize
            };
        }

        // Internal class to hold game state in memory
        private class PuzzleGameState
        {
            public string GameId { get; set; } = string.Empty;
            public Guid UserId { get; set; }
            public string Difficulty { get; set; } = "easy";
            public string ImageUrl { get; set; } = string.Empty;
            public int GridSize { get; set; }
        }
    }
}