namespace ApexAnalytics.API.DTOs
{
    public class CreateBodyRecordDto
    {
        public DateTime Date { get; set; }
        public double Weight { get; set; } // kg
        public double? Chest { get; set; }
        public double? Waist { get; set; }
        public double? Arms { get; set; }
        public double? Legs { get; set; }
        public double? Shoulders { get; set; }
    }
}