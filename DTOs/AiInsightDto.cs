namespace ApexAnalytics.API.DTOs
{
    public class AiInsightDto
    {
        public string Insight { get; set; } = string.Empty;
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    }
}