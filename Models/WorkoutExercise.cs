namespace ApexAnalytics.API.Models
{
    public class WorkoutExercise
    {
        public int Id { get; set; }
        public int SessionId { get; set; }
        public WorkoutSession Session { get; set; } = null!;
        public int ExerciseId { get; set; }
        public Exercise Exercise { get; set; } = null!;

        public List<ExerciseSet> Sets { get; set; } = new();
    }
}