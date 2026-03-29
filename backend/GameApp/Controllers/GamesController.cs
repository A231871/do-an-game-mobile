using GameApp.Core.Dtos;
using GameApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GameApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class GamesController : ControllerBase
    {
        private readonly IGameService _gameService;
        private readonly ICaroService _caroService;
        private readonly IPuzzleService _puzzleService;

        public GamesController(IGameService gameService, ICaroService caroService, IPuzzleService puzzleService)
        {
            _gameService = gameService;
            _caroService = caroService;
            _puzzleService = puzzleService;
        }

        private Guid GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                throw new UnauthorizedAccessException("User ID is missing or invalid.");
            }
            return userId;
        }

        // === UNIFIED GAME COMPLETION ENDPOINT ===
        [HttpPost("complete")]
        public async Task<IActionResult> CompleteGame([FromBody] GameCompleteRequestDto completeRequest)
        {
            try
            {
                var userId = GetUserId();
                var result = await _gameService.SubmitGameCompletion(userId, completeRequest);
                return Ok(new { success = true, message = $"{completeRequest.GameType} game completed and score saved.", data = result });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An internal error occurred.", error = ex.Message });
            }
        }

        // === CARO GAME ENDPOINTS ===
        [HttpPost("caro/start")]
        public IActionResult StartCaroGame([FromQuery] string difficulty = "easy")
        {
            var game = _caroService.StartNewGame(difficulty);
            return Ok(new { success = true, data = game });
        }

        [HttpPost("caro/move")]
        public IActionResult MakeCaroMove([FromBody] CaroMoveDto move)
        {
            var game = _caroService.MakeMove(move);
            if (!game.Success)
            {
                return BadRequest(new { success = false, message = game.Message });
            }
            return Ok(new { success = true, data = game });
        }

        // === PUZZLE GAME ENDPOINTS ===
        [HttpPost("puzzle/start")]
        [AllowAnonymous]
        public IActionResult StartPuzzle([FromBody] PuzzleStartRequestDto request)
        {
            try
            {
                var userId = GetUserId();
                var result = _puzzleService.StartNewGame(request, userId);
                return Ok(new { success = true, message = "Puzzle game started.", data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        // === TETRIS GAME ENDPOINTS ===
        // Note: Tetris is client-side, so we only need the "complete" endpoint which is already handled above.
        // No "start" or "move" endpoints are needed on the backend for Tetris.

        // === LEADERBOARD AND HISTORY ENDPOINTS ===
        [HttpGet("leaderboard/{gameType}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetGameLeaderboard(string gameType, [FromQuery] int top = 10)
        {
            var leaderboard = await _gameService.GetGameLeaderboard(gameType, top);
            return Ok(new { success = true, data = leaderboard });
        }

        [HttpGet("leaderboard/global")]
        [AllowAnonymous]
        public async Task<IActionResult> GetGlobalLeaderboard([FromQuery] int top = 10)
        {
            var leaderboard = await _gameService.GetGlobalLeaderboard(top);
            return Ok(new { success = true, data = leaderboard });
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetUserGameHistory([FromQuery] string? gameType = null)
        {
            var userId = GetUserId();
            var history = await _gameService.GetUserScores(userId, gameType);
            return Ok(new { success = true, data = history });
        }
    }
}