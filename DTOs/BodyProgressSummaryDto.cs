namespace ApexAnalytics.API.DTOs
{
    public class BodyProgressSummaryDto
    {
        public double CurrentWeight { get; set; }
        public double? CurrentBMI { get; set; }
        public double WeightChange { get; set; } // since first record
        public double AverageMonthlyChange { get; set; }
        public int TotalRecords { get; set; }
        public List<BodyRecordDto> History { get; set; } = new();
    }
}