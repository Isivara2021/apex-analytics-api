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
    public class WeeklyPlanController : ControllerBase
    {
        private readonly IWeeklyPlanService _planService;

        public WeeklyPlanController(IWeeklyPlanService planService)
        {
            _planService = planService;
        }

        // POST /api/weeklyplan
        [HttpPost]
        public async Task<IActionResult> CreatePlan(CreateWeeklyPlanDto dto)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var result = await _planService.CreatePlanAsync(userId.Value, dto);
            return Ok(result);
        }

        // GET /api/weeklyplan
        [HttpGet]
        public async Task<IActionResult> GetPlans()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var plans = await _planService.GetPlansAsync(userId.Value);
            return Ok(plans);
        }

        // GET /api/weeklyplan/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPlan(int id)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var plan = await _planService.GetPlanByIdAsync(userId.Value, id);
            if (plan == null) return NotFound();

            return Ok(plan);
        }

        // DELETE /api/weeklyplan/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlan(int id)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var result = await _planService.DeletePlanAsync(userId.Value, id);
            if (!result) return NotFound();

            return Ok("Plan deleted.");
        }

        private int? GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(claim, out var id)) return id;
            return null;
        }
    }
}