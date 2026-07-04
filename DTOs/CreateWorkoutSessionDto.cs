namespace ApexAnalytics.API.DTOs
{
    public class CreateWorkoutSessionDto
    {
        public DateTime Date { get; set; }
        public string WorkoutType { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public List<CreateWorkoutExerciseDto> Exercises { get; set; } = new();
    }
}