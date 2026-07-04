namespace ApexAnalytics.API.DTOs
{
    public class CreatePlanDayDto
    {
        public string DayOfWeek { get; set; } = string.Empty; // Monday, Tuesday, ...
        public string Label { get; set; } = string.Empty; // "Chest + Triceps" or "Rest"
        public List<CreatePlanExerciseDto> Exercises { get; set; } = new();
    }
}