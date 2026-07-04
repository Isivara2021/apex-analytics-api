using ApexAnalytics.API.DTOs;

namespace ApexAnalytics.API.Services
{
    public interface IAnalyticsDashboardService
    {
        Task<DashboardSummaryDto> GetDashboardAsync(int userId);
        Task<ExerciseProgressDto?> GetExerciseProgressAsync(int userId, int exerciseId);
    }
}