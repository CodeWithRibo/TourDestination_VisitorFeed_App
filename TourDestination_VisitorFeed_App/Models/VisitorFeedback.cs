using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TourDestination_VisitorFeed_App.Models
{
    /// <summary>
    /// Flexible MongoDB document representing visitor feedback for a destination.
    /// Extra/legacy fields are ignored gracefully during deserialization.
    /// </summary>
    [BsonIgnoreExtraElements]
    public sealed class VisitorFeedback
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public int DestinationId { get; set; }

        public string VisitorName { get; set; } = "Anonymous";

        public string? VisitorUsername { get; set; }

        public int Rating { get; set; } = 5;

        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime VisitDate { get; set; } = DateTime.UtcNow.Date;

        public string VisitType { get; set; } = "Solo";

        public string Comment { get; set; } = string.Empty;

        public List<string>? Tags { get; set; } = new();

        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string Status { get; set; } = "Visible";

        public string? AdminReply { get; set; }

        [BsonIgnore]
        public string FormattedTags =>
            Tags is { Count: > 0 } ? string.Join(", ", Tags) : "—";
    }
}
