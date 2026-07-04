namespace ApexAnalytics.API.DTOs
{
    public class CreateSetDto
    {
        public int SetNumber { get; set; }
        public double Weight { get; set; }
        public int Reps { get; set; }
        public int RestSeconds { get; set; }
    }
}