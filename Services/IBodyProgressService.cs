using ApexAnalytics.API.DTOs;

namespace ApexAnalytics.API.Services
{
    public interface IBodyProgressService
    {
        Task<BodyRecordDto> AddRecordAsync(int userId, CreateBodyRecordDto dto);
        Task<BodyProgressSummaryDto> GetSummaryAsync(int userId);
        Task<bool> DeleteRecordAsync(int userId, int recordId);
    }
}