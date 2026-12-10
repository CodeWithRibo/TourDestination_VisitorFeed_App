using MongoDB.Driver;
using TourDestination_VisitorFeed_App.Config;
using TourDestination_VisitorFeed_App.Models;

namespace TourDestination_VisitorFeed_App.Data.Mongo
{
    public sealed class MongoFeedbackRepository
    {
        private readonly IMongoCollection<VisitorFeedback> _collection;

        public MongoFeedbackRepository()
        {
            var settings = MongoClientSettings.FromConnectionString(DatabaseSettings.MongoConnectionString);
            settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
            var client = new MongoClient(settings);
            var database = client.GetDatabase(DatabaseSettings.MongoDatabaseName);
            _collection = database.GetCollection<VisitorFeedback>(DatabaseSettings.MongoFeedbackCollectionName);
        }

        public async Task<List<VisitorFeedback>> GetAllAsync()
        {
            return await _collection
                .Find(Builders<VisitorFeedback>.Filter.Empty)
                .SortByDescending(f => f.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<VisitorFeedback>> GetByDestinationIdAsync(int destinationId)
        {
            return await _collection
                .Find(f => f.DestinationId == destinationId)
                .SortByDescending(f => f.CreatedAt)
                .ToListAsync();
        }

        public async Task InsertAsync(VisitorFeedback feedback)
        {
            await _collection.InsertOneAsync(feedback);
        }

        public async Task<bool> UpdateAsync(VisitorFeedback feedback)
        {
            if (string.IsNullOrEmpty(feedback.Id))
                return false;

            var update = Builders<VisitorFeedback>.Update
                .Set(f => f.VisitorName, feedback.VisitorName)
                .Set(f => f.Rating, feedback.Rating)
                .Set(f => f.VisitDate, feedback.VisitDate)
                .Set(f => f.VisitType, feedback.VisitType)
                .Set(f => f.Comment, feedback.Comment)
                .Set(f => f.Tags, feedback.Tags)
                .Set(f => f.ImagePath, feedback.ImagePath);

            var result = await _collection.UpdateOneAsync(f => f.Id == feedback.Id, update);
            return result.ModifiedCount > 0 || result.MatchedCount > 0;
        }

        public async Task<bool> DeleteByIdAsync(string id)
        {
            var result = await _collection.DeleteOneAsync(f => f.Id == id);
            return result.DeletedCount > 0;
        }

        public async Task<bool> UpdateModerationAsync(string id, string status, string? adminReply)
        {
            var update = Builders<VisitorFeedback>.Update
                .Set(f => f.Status, status)
                .Set(f => f.AdminReply, string.IsNullOrWhiteSpace(adminReply) ? null : adminReply.Trim());

            var result = await _collection.UpdateOneAsync(f => f.Id == id, update);
            return result.ModifiedCount > 0 || result.MatchedCount > 0;
        }

        public async Task<long> DeleteByDestinationIdAsync(int destinationId)
        {
            var result = await _collection.DeleteManyAsync(f => f.DestinationId == destinationId);
            return result.DeletedCount;
        }

        public async Task SeedSampleFeedbackIfEmptyAsync(IReadOnlyList<Destination> destinations)
        {
            if (destinations.Count == 0)
                return;

            long existing = await _collection.CountDocumentsAsync(Builders<VisitorFeedback>.Filter.Empty);
            if (existing > 0)
                return;

            var seedFeedback = new List<VisitorFeedback>();
            var first = destinations[0];
            seedFeedback.Add(new VisitorFeedback
            {
                DestinationId = first.DestinationId,
                VisitorName = "Carl John",
                VisitorUsername = "visitor",
                Rating = 5,
                VisitDate = DateTime.UtcNow.Date.AddDays(-3),
                VisitType = "Solo",
                Comment = "Clean trails, great view, and easy parking. Sunset was unforgettable!",
                Tags = new List<string> { "scenic", "affordable", "sunset" },
                CreatedAt = DateTime.UtcNow.AddDays(-2)
            });

            if (destinations.Count > 1)
            {
                seedFeedback.Add(new VisitorFeedback
                {
                    DestinationId = destinations[1].DestinationId,
                    VisitorName = "Elena Reyes",
                    VisitorUsername = "visitor",
                    Rating = 4,
                    VisitDate = DateTime.UtcNow.Date.AddDays(-7),
                    VisitType = "Group",
                    Comment = "Chilly morning hike but the sea of clouds made every step worth it.",
                    Tags = new List<string> { "hiking", "sunrise", "nature" },
                    CreatedAt = DateTime.UtcNow.AddDays(-6)
                });
            }

            if (destinations.Count > 2)
            {
                seedFeedback.Add(new VisitorFeedback
                {
                    DestinationId = destinations[2].DestinationId,
                    VisitorName = "Marco Santos",
                    VisitorUsername = "visitor",
                    Rating = 5,
                    VisitDate = DateTime.UtcNow.Date.AddDays(-5),
                    VisitType = "Family",
                    Comment = "Rich history and well-preserved architecture. Great guided walking tour.",
                    Tags = new List<string> { "heritage", "family-friendly", "photography" },
                    CreatedAt = DateTime.UtcNow.AddDays(-4)
                });
            }

            if (seedFeedback.Count > 0)
                await _collection.InsertManyAsync(seedFeedback);
        }
    }
}
