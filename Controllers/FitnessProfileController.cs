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
    public class FitnessProfileController : ControllerBase
    {
        private readonly IFitnessProfileService _profileService;

        public FitnessProfileController(IFitnessProfileService profileService)
        {
            _profileService = profileService;
        }

        // GET /api/fitnessprofile
        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var profile = await _profileService.GetProfileAsync(userId.Value);
            if (profile == null) return NotFound("No fitness profile created yet.");

            return Ok(profile);
        }

        // PUT /api/fitnessprofile
        [HttpPut]
        public async Task<IActionResult> CreateOrUpdateProfile(CreateProfileDto dto)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var result = await _profileService.CreateOrUpdateProfileAsync(userId.Value, dto);
            return Ok(result);
        }

        private int? GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(claim, out var id)) return id;
            return null;
        }
    }
}