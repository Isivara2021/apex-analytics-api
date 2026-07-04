namespace ApexAnalytics.API.DTOs
{
    public class PersonalRecordDto
    {
        public string ExerciseName { get; set; } = string.Empty;
        public double Weight { get; set; }
        public int Reps { get; set; }
        public DateTime Date { get; set; }
    }

    public class DashboardSummaryDto
    {
        public int TotalWorkouts { get; set; }
        public int TrainingStreakDays { get; set; }
        public double TotalVolumeAllTime { get; set; }
        public double? CurrentWeight { get; set; }
        public double? CurrentBMI { get; set; }
        public List<PersonalRecordDto> TopPersonalRecords { get; set; } = new();
        public List<MuscleGroupStatsDto> MuscleGroupBreakdown { get; set; } = new();
    }
}