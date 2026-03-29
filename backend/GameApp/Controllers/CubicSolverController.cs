using GameApp.Core.Dtos;
using GameApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CubicSolverController : ControllerBase
    {
        private readonly ICubicSolverService _cubicSolverService;

        public CubicSolverController(ICubicSolverService cubicSolverService)
        {
            _cubicSolverService = cubicSolverService;
        }

        /// <summary>
        /// Analyzes a cube state and returns a solution algorithm.
        /// </summary>
        [HttpPost("solve")]
        public IActionResult SolveCube([FromBody] SolveCubicRequestDto request)
        {
            try
            {
                var solution = _cubicSolverService.SolveCube(request.CurrentState, request.SolutionType);
                if (!solution.Success)
                {
                    return BadRequest(new { success = false, message = solution.Message });
                }
                return Ok(new { success = true, data = solution });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Applies a single move (e.g., "R", "U'") to a cube state and returns the new state.
        /// </summary>
        [HttpPost("apply-move")]
        public IActionResult ApplyMove([FromBody] ApplyMoveDto request)
        {
            try
            {
                var newState = _cubicSolverService.ApplyMove(request.State, request.Move);
                return Ok(new { success = true, data = newState });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Generates a new, randomly scrambled cube.
        /// </summary>
        [HttpGet("scramble")]
        public IActionResult GetScrambledCube([FromQuery] int moves = 20)
        {
            var scrambledCube = _cubicSolverService.GenerateScrambledCube(moves);
            return Ok(new { success = true, data = scrambledCube });
        }

        /// <summary>
        /// Validates if the provided cube state is physically possible.
        /// </summary>
        [HttpPost("validate")]
        public IActionResult ValidateCube([FromBody] CubicStateDto state)
        {
            var isValid = _cubicSolverService.ValidateCubeState(state);
            return Ok(new { success = true, isValid });
        }
    }

    // Helper DTOs for this controller's specific actions
    public class ApplyMoveDto
    {
        public CubicStateDto State { get; set; } = new();
        public string Move { get; set; } = string.Empty;
    }

    public class CubicCompleteDto
    {
        public int MoveCount { get; set; }
        public int SolveTimeSeconds { get; set; }
        public int Difficulty { get; set; } // e.g., 1 for easy, 2 for optimal...
        public int Mistakes { get; set; }
        public string SolutionType { get; set; } = string.Empty;
    }
}