namespace ApexAnalytics.API.Models
{
    public class BodyRecord
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public double Weight { get; set; } // kg
        public double? Chest { get; set; }
        public double? Waist { get; set; }
        public double? Arms { get; set; }
        public double? Legs { get; set; }
        public double? Shoulders { get; set; }
    }
}