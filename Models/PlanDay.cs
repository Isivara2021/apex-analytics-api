namespace ApexAnalytics.API.Models
{
    public class PlanDay
    {
        public int Id { get; set; }
        public int PlanId { get; set; }
        public WeeklyPlan Plan { get; set; } = null!;
        public string DayOfWeek { get; set; } = string.Empty; // Monday, Tuesday...
        public string Label { get; set; } = string.Empty; // "Chest + Triceps" or "Rest"

        public List<PlanExercise> PlanExercises { get; set; } = new();
    }
}