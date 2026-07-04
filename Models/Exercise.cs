namespace ApexAnalytics.API.Models
{
    public class Exercise
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public ExerciseCategory Category { get; set; } = null!;
        public string Name { get; set; } = string.Empty;
        public string Equipment { get; set; } = string.Empty;
        public string Difficulty { get; set; } = string.Empty; // beginner/intermediate/advanced
        public string PrimaryMuscles { get; set; } = string.Empty;
        public string SecondaryMuscles { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Instructions { get; set; } = string.Empty; // store as line-separated steps
        public string CommonMistakes { get; set; } = string.Empty;
        public string Benefits { get; set; } = string.Empty;
    }
}
