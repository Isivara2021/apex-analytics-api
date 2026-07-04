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
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // GET /api/user/profile
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var profile = await _userService.GetProfileAsync(userId.Value);
            if (profile == null) return NotFound("User not found.");

            return Ok(profile);
        }

        // GET /api/user/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null) return NotFound("User not found.");

            return Ok(user);
        }

        // PUT /api/user/update
        [HttpPut("update")]
        public async Task<IActionResult> UpdateUser(UpdateUserDto dto)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var result = await _userService.UpdateUserAsync(userId.Value, dto);
            if (result == null)
                return BadRequest("Username or email already taken.");

            return Ok(result);
        }

        // DELETE /api/user/delete
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteUser()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var result = await _userService.DeleteUserAsync(userId.Value);
            if (!result) return NotFound("User not found.");

            return Ok("User deleted successfully.");
        }

        // Helper to extract user ID from JWT token
        private int? GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(claim, out var id)) return id;
            return null;
        }
    }
}