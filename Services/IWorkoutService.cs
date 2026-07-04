using ApexAnalytics.API.DTOs;

namespace ApexAnalytics.API.Services
{
    public interface IWorkoutService
    {
        Task<WorkoutSessionDto> CreateSessionAsync(int userId, CreateWorkoutSessionDto dto);
        Task<List<WorkoutSessionDto>> GetHistoryAsync(int userId);
        Task<WorkoutSessionDto?> GetSessionByIdAsync(int userId, int sessionId);
        Task<bool> DeleteSessionAsync(int userId, int sessionId);
    }
}