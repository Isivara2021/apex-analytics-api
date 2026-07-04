using System.Security.Claims;
using ApexAnalytics.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApexAnalytics.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AiAssistantController : ControllerBase
    {
        private readonly IAiAssistantService _aiAssistantService;

        public AiAssistantController(IAiAssistantService aiAssistantService)
        {
            _aiAssistantService = aiAssistantService;
        }

        // GET /api/aiassistant/insight
        [HttpGet("insight")]
        public async Task<IActionResult> GetInsight()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            try
            {
                var insight = await _aiAssistantService.GenerateInsightAsync(userId.Value);
                return Ok(insight);
            }
            catch (Exception ex)
            {
                return StatusCode(502, new { error = "AI service is temporarily unavailable.", details = ex.Message });
            }
        }

        private int? GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(claim, out var id)) return id;
            return null;
        }
    }
}