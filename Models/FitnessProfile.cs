namespace ApexAnalytics.API.Models
{
    public class FitnessProfile
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public double Height { get; set; } // cm
        public double Weight { get; set; } // kg
        public string TrainingExperience { get; set; } = string.Empty; // beginner/intermediate/advanced
        public string Goal { get; set; } = string.Empty; // muscle_gain/fat_loss/strength/maintenance
    }
}