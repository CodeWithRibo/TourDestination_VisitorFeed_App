namespace TourDestination_VisitorFeed_App.Models
{
    public sealed class Destination
    {
        public int DestinationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal EntryFee { get; set; }
        public string OpeningHours { get; set; } = string.Empty;
        public string OperatingDays { get; set; } = "Mon,Tue,Wed,Thu,Fri,Sat,Sun";
        public string? Description { get; set; }
        public string? ImagePath { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
