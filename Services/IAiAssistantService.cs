using ApexAnalytics.API.DTOs;

namespace ApexAnalytics.API.Services
{
    public interface IAiAssistantService
    {
        Task<AiInsightDto> GenerateInsightAsync(int userId);
    }
}