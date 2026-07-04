namespace ApexAnalytics.API.Models
{
    public class PlanExercise
    {
        public int Id { get; set; }
        public int PlanDayId { get; set; }
        public PlanDay PlanDay { get; set; } = null!;
        public int ExerciseId { get; set; }
        public Exercise Exercise { get; set; } = null!;
        public int TargetSets { get; set; }
        public int TargetReps { get; set; }
    }
}