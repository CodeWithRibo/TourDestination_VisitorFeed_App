namespace TourDestination_VisitorFeed_App.Models
{
    /// <summary>
    /// Combined view model merging MySQL Destination data with aggregated MongoDB rating metrics.
    /// </summary>
    public sealed class DestinationDisplayItem
    {
        public int DestinationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal EntryFee { get; set; }
        public string OpeningHours { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImagePath { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public string EntryFeeDisplay => EntryFee <= 0m ? "Free" : $"₱{EntryFee:N2}";
        public string RatingDisplay => ReviewCount > 0 ? $"{AverageRating:F1} ★ ({ReviewCount})" : "No reviews";
        public string StatusDisplay => IsOpenNow() ? "Open Now" : "Closed";

        public bool IsOpenNow()
        {
            if (string.IsNullOrWhiteSpace(OpeningHours))
                return false;

            var parts = OpeningHours.Split('-', StringSplitOptions.TrimEntries);
            if (parts.Length != 2)
                return false;

            if (!DateTime.TryParse(parts[0], System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out var open) ||
                !DateTime.TryParse(parts[1], System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out var close))
            {
                return false;
            }

            var now = DateTime.Now.TimeOfDay;
            return now >= open.TimeOfDay && now <= close.TimeOfDay;
        }
    }

    public sealed class DashboardMetrics
    {
        public int TotalDestinations { get; set; }
        public int TotalFeedbackCount { get; set; }
        public double OverallAverageRating { get; set; }
        public int FreeDestinationsCount { get; set; }
        public string TopRatedDestinationName { get; set; } = "N/A";
        public double TopRatedDestinationScore { get; set; }
    }
}
