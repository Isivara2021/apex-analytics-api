namespace ApexAnalytics.API.DTOs
{
    public class FitnessProfileDto
    {
        public int Id { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public double Height { get; set; }
        public double Weight { get; set; }
        public double BMI { get; set; }
        public string TrainingExperience { get; set; } = string.Empty;
        public string Goal { get; set; } = string.Empty;
    }
}