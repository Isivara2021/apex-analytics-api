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
    public class BodyProgressController : ControllerBase
    {
        private readonly IBodyProgressService _bodyProgressService;

        public BodyProgressController(IBodyProgressService bodyProgressService)
        {
            _bodyProgressService = bodyProgressService;
        }

        // POST /api/bodyprogress/record
        [HttpPost("record")]
        public async Task<IActionResult> AddRecord(CreateBodyRecordDto dto)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var result = await _bodyProgressService.AddRecordAsync(userId.Value, dto);
            return Ok(result);
        }

        // GET /api/bodyprogress/summary
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var summary = await _bodyProgressService.GetSummaryAsync(userId.Value);
            return Ok(summary);
        }

        // DELETE /api/bodyprogress/record/{id}
        [HttpDelete("record/{id}")]
        public async Task<IActionResult> DeleteRecord(int id)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var result = await _bodyProgressService.DeleteRecordAsync(userId.Value, id);
            if (!result) return NotFound();

            return Ok("Record deleted.");
        }

        private int? GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(claim, out var id)) return id;
            return null;
        }
    }
}