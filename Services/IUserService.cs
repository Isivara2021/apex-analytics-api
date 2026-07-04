using ApexAnalytics.API.DTOs;

namespace ApexAnalytics.API.Services
{
    public interface IUserService
    {
        Task<UserProfileDto?> GetProfileAsync(int userId);
        Task<UserProfileDto?> GetUserByIdAsync(int userId);
        Task<UserProfileDto?> UpdateUserAsync(int userId, UpdateUserDto dto);
        Task<bool> DeleteUserAsync(int userId);
    }
}