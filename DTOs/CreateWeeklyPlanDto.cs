namespace ApexAnalytics.API.DTOs
{
    public class CreateWeeklyPlanDto
    {
        public string Name { get; set; } = string.Empty; // "Push Pull Legs"
        public List<CreatePlanDayDto> Days { get; set; } = new();
    }
}