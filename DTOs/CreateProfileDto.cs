namespace ApexAnalytics.API.DTOs
{
    public class CreateProfileDto
    {
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public double Height { get; set; } // cm
        public double Weight { get; set; } // kg
        public string TrainingExperience { get; set; } = string.Empty;
        public string Goal { get; set; } = string.Empty;
    }
}