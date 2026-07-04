namespace ApexAnalytics.API.DTOs
{
    public class CreateWorkoutExerciseDto
    {
        public int ExerciseId { get; set; }
        public List<CreateSetDto> Sets { get; set; } = new();
    }
}