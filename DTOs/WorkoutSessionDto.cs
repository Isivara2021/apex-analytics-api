namespace ApexAnalytics.API.DTOs
{
    public class SetDto
    {
        public int Id { get; set; }
        public int SetNumber { get; set; }
        public double Weight { get; set; }
        public int Reps { get; set; }
        public int RestSeconds { get; set; }
    }

    public class WorkoutExerciseDto
    {
        public int Id { get; set; }
        public int ExerciseId { get; set; }
        public string ExerciseName { get; set; } = string.Empty;
        public List<SetDto> Sets { get; set; } = new();
        public double TotalVolume { get; set; } // weight * reps summed across sets
    }

    public class WorkoutSessionDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string WorkoutType { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public List<WorkoutExerciseDto> Exercises { get; set; } = new();
        public double TotalVolume { get; set; }
    }
}