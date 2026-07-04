namespace ApexAnalytics.API.Models
{
    public class WeeklyPlan
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public string Name { get; set; } = string.Empty; // e.g. "Push Pull Legs"

        public List<PlanDay> PlanDays { get; set; } = new();
    }
}
