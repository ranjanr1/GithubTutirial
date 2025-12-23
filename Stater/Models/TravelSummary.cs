namespace USATravelTracker.Models
{
    public class TravelSummary
    {
        public int TotalTrips { get; set; }
        public int TotalDaysInUSA { get; set; }
        public DateTime? FirstEntryDate { get; set; }
        public DateTime? LastExitDate { get; set; }
        public Dictionary<int, int> DaysByYear { get; set; } = new();
        public Dictionary<string, int> DaysByVisaType { get; set; } = new();
    }
}
