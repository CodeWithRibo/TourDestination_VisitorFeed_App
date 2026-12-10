namespace TourDestination_VisitorFeed_App.Config
{
    public static class DatabaseSettings
    {
        public static string MySqlConnectionString { get; } =
            "Server=localhost;Port=3306;Database=TourismDirectoryDB;User ID=root;Password=Pogi12345;AllowUserVariables=True;";
   
        public static string MySqlServerConnectionString { get; } =
            "Server=localhost;Port=3306;User ID=root;Password=Pogi12345;AllowUserVariables=True;";

        public static string MySqlDatabaseName { get; } = "TourismDirectoryDB";

        public static string MongoConnectionString { get; } = "mongodb://localhost:27017";

        public static string MongoDatabaseName { get; } = "TourismFeedbackDB";

        public static string MongoFeedbackCollectionName { get; } = "VisitorFeedback";

        public static string DestinationImagesFolder { get; } =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DestinationImages");

        public static string FeedbackImagesFolder { get; } =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FeedbackImages");
    }
}
