namespace ApexAnalytics.API.Models
{
    public class ExerciseSet
    {
        public int Id { get; set; }
        public int WorkoutExerciseId { get; set; }
        public WorkoutExercise WorkoutExercise { get; set; } = null!;
        public int SetNumber { get; set; }
        public double Weight { get; set; } // kg
        public int Reps { get; set; }
        public int RestSeconds { get; set; }
    }
}