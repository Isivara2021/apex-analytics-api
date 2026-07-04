namespace ApexAnalytics.API.DTOs
{
    public class PlanExerciseDto
    {
        public int Id { get; set; }
        public int ExerciseId { get; set; }
        public string ExerciseName { get; set; } = string.Empty;
        public int TargetSets { get; set; }
        public int TargetReps { get; set; }
    }

    public class PlanDayDto
    {
        public int Id { get; set; }
        public string DayOfWeek { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public List<PlanExerciseDto> Exercises { get; set; } = new();
    }

    public class WeeklyPlanDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<PlanDayDto> Days { get; set; } = new();
    }
}