using MySqlConnector;
using TourDestination_VisitorFeed_App.Config;
using TourDestination_VisitorFeed_App.Services;

namespace TourDestination_VisitorFeed_App.Data.MySql
{

    public static class DatabaseInitializer
    {
        public static async Task InitializeMySqlAsync()
        {
            await using (var serverConn = new MySqlConnection(DatabaseSettings.MySqlServerConnectionString))
            {
                await serverConn.OpenAsync();
                string createDbSql = $@"
                    CREATE DATABASE IF NOT EXISTS `{DatabaseSettings.MySqlDatabaseName}`
                    CHARACTER SET utf8mb4
                    COLLATE utf8mb4_unicode_ci;";
                await using var cmd = new MySqlCommand(createDbSql, serverConn);
                await cmd.ExecuteNonQueryAsync();
            }

            await using var conn = new MySqlConnection(DatabaseSettings.MySqlConnectionString);
            await conn.OpenAsync();

            const string createUsersTableSql = @"
                CREATE TABLE IF NOT EXISTS `Users` (
                    `UserId` INT NOT NULL AUTO_INCREMENT,
                    `Username` VARCHAR(50) NOT NULL,
                    `PasswordHash` VARCHAR(255) NOT NULL,
                    `FullName` VARCHAR(100) NOT NULL,
                    `Role` ENUM('Admin', 'Visitor') NOT NULL DEFAULT 'Visitor',
                    `CreatedAt` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    PRIMARY KEY (`UserId`),
                    UNIQUE KEY `UX_Users_Username` (`Username`)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";

            const string createDestinationsTableSql = @"
                CREATE TABLE IF NOT EXISTS `Destinations` (
                    `DestinationId` INT NOT NULL AUTO_INCREMENT,
                    `Name` VARCHAR(120) NOT NULL,
                    `Category` VARCHAR(60) NOT NULL,
                    `Location` VARCHAR(150) NOT NULL,
                    `EntryFee` DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
                    `OpeningHours` VARCHAR(80) NOT NULL,
                    `OperatingDays` VARCHAR(60) NOT NULL DEFAULT 'Mon,Tue,Wed,Thu,Fri,Sat,Sun',
                    `Description` TEXT NULL,
                    `ImagePath` VARCHAR(500) NULL,
                    `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
                    `CreatedAt` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    `UpdatedAt` DATETIME NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
                    PRIMARY KEY (`DestinationId`),
                    INDEX `IX_Destinations_Category` (`Category`),
                    INDEX `IX_Destinations_IsActive` (`IsActive`),
                    INDEX `IX_Destinations_Name_Location` (`Name`, `Location`)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";

            await using (var cmd = new MySqlCommand(createUsersTableSql, conn))
                await cmd.ExecuteNonQueryAsync();

            await using (var cmd = new MySqlCommand(createDestinationsTableSql, conn))
                await cmd.ExecuteNonQueryAsync();

            await SeedUsersIfEmptyAsync(conn);
            await SeedDestinationsIfEmptyAsync(conn);
        }

        private static async Task SeedUsersIfEmptyAsync(MySqlConnection conn)
        {
            await using var countCmd = new MySqlCommand("SELECT COUNT(*) FROM `Users`;", conn);
            long userCount = Convert.ToInt64(await countCmd.ExecuteScalarAsync());
            if (userCount > 0)
                return;

            const string insertUserSql = @"
                INSERT INTO `Users` (`Username`, `PasswordHash`, `FullName`, `Role`)
                VALUES (@Username, @PasswordHash, @FullName, @Role);";

            var defaultUsers = new[]
            {
                ("admin", "Admin@123", "System Administrator", "Admin"),
                ("visitor", "Visitor@123", "Carl John", "Visitor")
            };

            foreach (var (username, password, fullName, role) in defaultUsers)
            {
                await using var cmd = new MySqlCommand(insertUserSql, conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@PasswordHash", PasswordHasher.HashPassword(password));
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Role", role);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        private static async Task SeedDestinationsIfEmptyAsync(MySqlConnection conn)
        {
            await using var countCmd = new MySqlCommand("SELECT COUNT(*) FROM `Destinations`;", conn);
            long destCount = Convert.ToInt64(await countCmd.ExecuteScalarAsync());
            if (destCount > 0)
                return;

            const string insertSql = @"
                INSERT INTO `Destinations`
                    (`Name`, `Category`, `Location`, `EntryFee`, `OpeningHours`, `Description`, `ImagePath`, `IsActive`)
                VALUES
                    (@Name, @Category, @Location, @EntryFee, @OpeningHours, @Description, NULL, 1);";

            var samples = new (string Name, string Category, string Location, decimal Fee, string Hours, string Desc)[]
            {
                ("White Beach Boracay", "Beach", "Malay, Aklan", 0.00m, "05:00 AM - 10:00 PM",
                 "World-famous powdery white sand coastline with crystal-clear turquoise waters, sunset sailing, and beachfront dining."),
                ("Mt. Pulag National Park", "Mountain", "Bokod, Benguet", 175.00m, "04:00 AM - 05:00 PM",
                 "Luzon's highest peak renowned for its dramatic sea of clouds at sunrise, mossy pine forests, and dwarf bamboo grasslands."),
                ("Intramuros Walled City", "Heritage", "Manila, Metro Manila", 75.00m, "08:00 AM - 06:00 PM",
                 "Historic 16th-century Spanish colonial fortress featuring cobblestone streets, Fort Santiago, and San Agustin Church."),
                ("Rizal Park (Luneta)", "Park", "Ermita, Manila", 0.00m, "05:00 AM - 09:00 PM",
                 "Expansive urban heritage park with landscaped gardens, open-air lawns, musical fountains, and the Rizal Monument."),
                ("Kawasan Falls", "Waterfall", "Badian, Cebu", 45.00m, "06:00 AM - 05:00 PM",
                 "Multi-tiered turquoise cascade nestled in lush tropical jungle, popular for swimming, bamboo rafting, and canyoneering."),
                ("BGC High Street", "City", "Taguig, Metro Manila", 0.00m, "06:00 AM - 11:00 PM",
                 "Modern walkable lifestyle district featuring public art installations, boutique cafes, green parks, and weekend markets.")
            };

            foreach (var s in samples)
            {
                await using var cmd = new MySqlCommand(insertSql, conn);
                cmd.Parameters.AddWithValue("@Name", s.Name);
                cmd.Parameters.AddWithValue("@Category", s.Category);
                cmd.Parameters.AddWithValue("@Location", s.Location);
                cmd.Parameters.AddWithValue("@EntryFee", s.Fee);
                cmd.Parameters.AddWithValue("@OpeningHours", s.Hours);
                cmd.Parameters.AddWithValue("@Description", s.Desc);
                await cmd.ExecuteNonQueryAsync();
            }
        }
    }
}
