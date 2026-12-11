using TourDestination_VisitorFeed_App.Models;

namespace TourDestination_VisitorFeed_App.Services
{
    public static class RatingService
    {
        public static (List<DestinationDisplayItem> Items, DashboardMetrics Metrics) Combine(
            IReadOnlyList<Destination> destinations,
            IReadOnlyList<VisitorFeedback> allFeedback)
        {
            var grouped = allFeedback
                .GroupBy(f => f.DestinationId)
                .ToDictionary(
                    g => g.Key,
                    g => (
                        Average: Math.Round(g.Average(x => Math.Clamp(x.Rating, 1, 5)), 1),
                        Count: g.Count()
                    ));

            var items = destinations.Select(d =>
            {
                grouped.TryGetValue(d.DestinationId, out var stats);
                return new DestinationDisplayItem
                {
                    DestinationId = d.DestinationId,
                    Name = d.Name,
                    Category = d.Category,
                    Location = d.Location,
                    EntryFee = d.EntryFee,
                    OpeningHours = d.OpeningHours,
                    OperatingDays = d.OperatingDays,
                    Description = d.Description,
                    ImagePath = d.ImagePath,
                    AverageRating = stats.Count > 0 ? stats.Average : 0.0,
                    ReviewCount = stats.Count,
                    CreatedAt = d.CreatedAt,
                    UpdatedAt = d.UpdatedAt
                };
            }).ToList();

            var reviewedItems = items.Where(i => i.ReviewCount > 0).ToList();
            var topRated = reviewedItems
                .OrderByDescending(i => i.AverageRating)
                .ThenByDescending(i => i.ReviewCount)
                .FirstOrDefault();

            var metrics = new DashboardMetrics
            {
                TotalDestinations = items.Count,
                TotalFeedbackCount = allFeedback.Count,
                OverallAverageRating = allFeedback.Count > 0
                    ? Math.Round(allFeedback.Average(f => Math.Clamp(f.Rating, 1, 5)), 1)
                    : 0.0,
                FreeDestinationsCount = items.Count(i => i.EntryFee <= 0m),
                TopRatedDestinationName = topRated?.Name ?? "N/A",
                TopRatedDestinationScore = topRated?.AverageRating ?? 0.0
            };

            return (items, metrics);
        }
    }
}
