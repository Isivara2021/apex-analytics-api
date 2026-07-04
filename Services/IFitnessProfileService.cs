using ApexAnalytics.API.DTOs;

namespace ApexAnalytics.API.Services
{
    public interface IFitnessProfileService
    {
        Task<FitnessProfileDto?> GetProfileAsync(int userId);
        Task<FitnessProfileDto> CreateOrUpdateProfileAsync(int userId, CreateProfileDto dto);
    }
}