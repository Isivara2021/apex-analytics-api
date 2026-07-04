namespace ApexAnalytics.API.DTOs
{
    public class ExerciseProgressPointDto
    {
        public DateTime Date { get; set; }
        public double MaxWeight { get; set; }
        public double TotalVolume { get; set; }
    }

    public class ExerciseProgressDto
    {
        public int ExerciseId { get; set; }
        public string ExerciseName { get; set; } = string.Empty;
        public List<ExerciseProgressPointDto> History { get; set; } = new();
        public double PersonalRecord { get; set; } // highest single-set weight ever
    }
}