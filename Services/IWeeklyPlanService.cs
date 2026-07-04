using ApexAnalytics.API.DTOs;

namespace ApexAnalytics.API.Services
{
    public interface IWeeklyPlanService
    {
        Task<WeeklyPlanDto> CreatePlanAsync(int userId, CreateWeeklyPlanDto dto);
        Task<List<WeeklyPlanDto>> GetPlansAsync(int userId);
        Task<WeeklyPlanDto?> GetPlanByIdAsync(int userId, int planId);
        Task<bool> DeletePlanAsync(int userId, int planId);
    }
}