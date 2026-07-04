using System.Security.Claims;
using ApexAnalytics.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApexAnalytics.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AnalyticsDashboardController : ControllerBase
    {
        private readonly IAnalyticsDashboardService _dashboardService;

        public AnalyticsDashboardController(IAnalyticsDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        // GET /api/analyticsdashboard
        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var dashboard = await _dashboardService.GetDashboardAsync(userId.Value);
            return Ok(dashboard);
        }

        // GET /api/analyticsdashboard/exercise/{exerciseId}
        [HttpGet("exercise/{exerciseId}")]
        public async Task<IActionResult> GetExerciseProgress(int exerciseId)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var progress = await _dashboardService.GetExerciseProgressAsync(userId.Value, exerciseId);
            if (progress == null) return NotFound();

            return Ok(progress);
        }

        private int? GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(claim, out var id)) return id;
            return null;
        }
    }
}