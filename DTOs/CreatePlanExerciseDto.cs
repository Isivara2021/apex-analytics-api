namespace ApexAnalytics.API.DTOs
{
    public class CreatePlanExerciseDto
    {
        public int ExerciseId { get; set; }
        public int TargetSets { get; set; }
        public int TargetReps { get; set; }
    }
}