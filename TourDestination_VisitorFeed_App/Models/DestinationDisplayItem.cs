using TourDestination_VisitorFeed_App.Services;

namespace TourDestination_VisitorFeed_App.Models
{

    public sealed class DestinationDisplayItem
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
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public string EntryFeeDisplay => EntryFee <= 0m ? "Free" : $"₱{EntryFee:N2}";
        public string RatingDisplay => ReviewCount > 0 ? $"{AverageRating:F1} ★ ({ReviewCount})" : "No reviews";
        public string StatusDisplay => IsOpenNow() ? "Open Now" : "Closed";
        public string ScheduleDisplay => $"{FormatOperatingDays(OperatingDays)} • {OpeningHours}";

        public bool IsOpenNow()
        {
            if (string.IsNullOrWhiteSpace(OpeningHours))
                return false;

            var parts = OpeningHours.Split('-', StringSplitOptions.TrimEntries);
            if (parts.Length != 2)
                return false;

            if (!DateTime.TryParse(parts[0], System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out var openDt) ||
                !DateTime.TryParse(parts[1], System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out var closeDt))
            {
                return false;
            }

            var nowPht = PhilippineTimeHelper.Now;
            var currentTime = new TimeSpan(nowPht.Hour, nowPht.Minute, nowPht.Second);
            var open = new TimeSpan(openDt.Hour, openDt.Minute, openDt.Second);
            var close = new TimeSpan(closeDt.Hour, closeDt.Minute, closeDt.Second);

            var activeDays = ParseOperatingDays(OperatingDays);

            if (open == close)
                return activeDays.Contains(nowPht.DayOfWeek);

            if (close > open)
                return currentTime >= open && currentTime < close && activeDays.Contains(nowPht.DayOfWeek);

            // Crosses midnight (e.g., 10:00 AM - 12:00 AM or 08:00 AM - 02:00 AM)
            if (currentTime >= open)
                return activeDays.Contains(nowPht.DayOfWeek);

            if (currentTime < close)
                return activeDays.Contains(nowPht.AddDays(-1).DayOfWeek);

            return false;
        }

        public static HashSet<DayOfWeek> ParseOperatingDays(string? operatingDays)
        {
            if (string.IsNullOrWhiteSpace(operatingDays) ||
                operatingDays.Equals("Daily", StringComparison.OrdinalIgnoreCase))
            {
                return new HashSet<DayOfWeek>
                {
                    DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                    DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
                };
            }

            if (operatingDays.Equals("Weekdays", StringComparison.OrdinalIgnoreCase))
            {
                return new HashSet<DayOfWeek>
                {
                    DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                    DayOfWeek.Thursday, DayOfWeek.Friday
                };
            }

            if (operatingDays.Equals("Weekends", StringComparison.OrdinalIgnoreCase))
            {
                return new HashSet<DayOfWeek> { DayOfWeek.Saturday, DayOfWeek.Sunday };
            }

            var set = new HashSet<DayOfWeek>();
            foreach (var token in operatingDays.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                switch (token.ToLowerInvariant())
                {
                    case "mon": case "monday": set.Add(DayOfWeek.Monday); break;
                    case "tue": case "tuesday": set.Add(DayOfWeek.Tuesday); break;
                    case "wed": case "wednesday": set.Add(DayOfWeek.Wednesday); break;
                    case "thu": case "thursday": set.Add(DayOfWeek.Thursday); break;
                    case "fri": case "friday": set.Add(DayOfWeek.Friday); break;
                    case "sat": case "saturday": set.Add(DayOfWeek.Saturday); break;
                    case "sun": case "sunday": set.Add(DayOfWeek.Sunday); break;
                }
            }

            if (set.Count == 0)
            {
                set.UnionWith(new[]
                {
                    DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                    DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
                });
            }

            return set;
        }

        public static string FormatOperatingDays(string? operatingDays)
        {
            var set = ParseOperatingDays(operatingDays);
            if (set.Count == 7)
                return "Daily";
            if (set.Count == 5 &&
                set.Contains(DayOfWeek.Monday) && set.Contains(DayOfWeek.Tuesday) &&
                set.Contains(DayOfWeek.Wednesday) && set.Contains(DayOfWeek.Thursday) &&
                set.Contains(DayOfWeek.Friday))
                return "Weekdays";
            if (set.Count == 2 && set.Contains(DayOfWeek.Saturday) && set.Contains(DayOfWeek.Sunday))
                return "Weekends";

            var ordered = new (DayOfWeek Day, string Label)[]
            {
                (DayOfWeek.Monday, "Mon"),
                (DayOfWeek.Tuesday, "Tue"),
                (DayOfWeek.Wednesday, "Wed"),
                (DayOfWeek.Thursday, "Thu"),
                (DayOfWeek.Friday, "Fri"),
                (DayOfWeek.Saturday, "Sat"),
                (DayOfWeek.Sunday, "Sun")
            };

            return string.Join(", ", ordered.Where(o => set.Contains(o.Day)).Select(o => o.Label));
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
