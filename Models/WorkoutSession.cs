namespace ApexAnalytics.API.Models
{
    public class WorkoutSession
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public string WorkoutType { get; set; } = string.Empty; // e.g. "Chest Day"
        public string Notes { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }

        public List<WorkoutExercise> WorkoutExercises { get; set; } = new();
    }
}