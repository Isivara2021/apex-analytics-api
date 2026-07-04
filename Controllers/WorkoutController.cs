using System.Security.Claims;
using ApexAnalytics.API.DTOs;
using ApexAnalytics.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApexAnalytics.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WorkoutController : ControllerBase
    {
        private readonly IWorkoutService _workoutService;

        public WorkoutController(IWorkoutService workoutService)
        {
            _workoutService = workoutService;
        }

        // POST /api/workout/session
        [HttpPost("session")]
        public async Task<IActionResult> CreateSession(CreateWorkoutSessionDto dto)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var result = await _workoutService.CreateSessionAsync(userId.Value, dto);
            return Ok(result);
        }

        // GET /api/workout/history
        [HttpGet("history")]
        public async Task<IActionResult> GetHistory()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var history = await _workoutService.GetHistoryAsync(userId.Value);
            return Ok(history);
        }

        // GET /api/workout/session/{id}
        [HttpGet("session/{id}")]
        public async Task<IActionResult> GetSession(int id)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var session = await _workoutService.GetSessionByIdAsync(userId.Value, id);
            if (session == null) return NotFound();

            return Ok(session);
        }

        // DELETE /api/workout/session/{id}
        [HttpDelete("session/{id}")]
        public async Task<IActionResult> DeleteSession(int id)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var result = await _workoutService.DeleteSessionAsync(userId.Value, id);
            if (!result) return NotFound();

            return Ok("Session deleted.");
        }

        private int? GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(claim, out var id)) return id;
            return null;
        }
    }
}