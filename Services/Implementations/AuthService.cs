using ApexAnalytics.API.Data;
using ApexAnalytics.API.DTOs;
using ApexAnalytics.API.Models;
using ApexAnalytics.API.Security;
using Microsoft.EntityFrameworkCore;

namespace ApexAnalytics.API.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private const int MaxAcceptedBcryptWorkFactor = 14;
        private readonly ApplicationDbContext _context;
        private readonly JwtTokenGenerator _jwtTokenGenerator;

        public AuthService(ApplicationDbContext context, JwtTokenGenerator jwtTokenGenerator)
        {
            _context = context;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
        {
            // Check if email already exists
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return null;

            // Check if username already exists
            if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
                return null;

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new AuthResponseDto
            {
                Token = _jwtTokenGenerator.GenerateToken(user),
                Username = user.Username,
                Email = user.Email
            };
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null) return null;

            if (!CanVerifyPasswordHash(user.PasswordHash))
                return null;

            try
            {
                if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                    return null;
            }
            catch (BCrypt.Net.SaltParseException)
            {
                return null;
            }

            return new AuthResponseDto
            {
                Token = _jwtTokenGenerator.GenerateToken(user),
                Username = user.Username,
                Email = user.Email
            };
        }

        private static bool CanVerifyPasswordHash(string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
                return false;

            var parts = passwordHash.Split('$');
            if (parts.Length < 4 || !int.TryParse(parts[2], out var workFactor))
                return false;

            return workFactor <= MaxAcceptedBcryptWorkFactor;
        }
    }
}
