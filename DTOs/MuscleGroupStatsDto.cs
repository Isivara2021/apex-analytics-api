namespace ApexAnalytics.API.DTOs
{
    public class MuscleGroupStatsDto
    {
        public string Category { get; set; } = string.Empty;
        public int SessionsCount { get; set; }
        public double TotalVolume { get; set; }
        public double TrainingFrequencyPerWeek { get; set; }
    }
}