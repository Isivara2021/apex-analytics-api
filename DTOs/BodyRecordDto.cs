namespace ApexAnalytics.API.DTOs
{
    public class BodyRecordDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public double Weight { get; set; }
        public double? BMI { get; set; }
        public double? Chest { get; set; }
        public double? Waist { get; set; }
        public double? Arms { get; set; }
        public double? Legs { get; set; }
        public double? Shoulders { get; set; }
    }
}