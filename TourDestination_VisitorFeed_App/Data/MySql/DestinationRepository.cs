using MySqlConnector;
using TourDestination_VisitorFeed_App.Config;
using TourDestination_VisitorFeed_App.Models;

namespace TourDestination_VisitorFeed_App.Data.MySql
{
    public sealed class DestinationRepository
    {
        private static bool _operatingDaysColumnChecked;

        private static async Task EnsureOperatingDaysColumnAsync(MySqlConnection conn)
        {
            if (_operatingDaysColumnChecked)
                return;

            const string checkSql = @"
                SELECT COUNT(*)
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_SCHEMA = DATABASE()
                  AND TABLE_NAME = 'Destinations'
                  AND COLUMN_NAME = 'OperatingDays';";

            await using var checkCmd = new MySqlCommand(checkSql, conn);
            long exists = Convert.ToInt64(await checkCmd.ExecuteScalarAsync());
            if (exists == 0)
            {
                const string alterSql = @"
                    ALTER TABLE `Destinations`
                    ADD COLUMN `OperatingDays` VARCHAR(64) NOT NULL DEFAULT 'Mon,Tue,Wed,Thu,Fri,Sat,Sun'
                    AFTER `OpeningHours`;";
                await using var alterCmd = new MySqlCommand(alterSql, conn);
                await alterCmd.ExecuteNonQueryAsync();
            }

            _operatingDaysColumnChecked = true;
        }

        public async Task<List<Destination>> GetAllActiveAsync()
        {
            const string sql = @"
                SELECT `DestinationId`, `Name`, `Category`, `Location`, `EntryFee`,
                       `OpeningHours`, `OperatingDays`, `Description`, `ImagePath`, `IsActive`, `CreatedAt`, `UpdatedAt`
                FROM `Destinations`
                WHERE `IsActive` = 1
                ORDER BY `Name` ASC;";

            var list = new List<Destination>();
            await using var conn = new MySqlConnection(DatabaseSettings.MySqlConnectionString);
            await conn.OpenAsync();
            await EnsureOperatingDaysColumnAsync(conn);

            await using var cmd = new MySqlCommand(sql, conn);
            await using var reader = await cmd.ExecuteReaderAsync();

            int ordDays = reader.GetOrdinal("OperatingDays");
            int ordDesc = reader.GetOrdinal("Description");
            int ordImg = reader.GetOrdinal("ImagePath");
            int ordUpdated = reader.GetOrdinal("UpdatedAt");

            while (await reader.ReadAsync())
            {
                list.Add(new Destination
                {
                    DestinationId = reader.GetInt32("DestinationId"),
                    Name = reader.GetString("Name"),
                    Category = reader.GetString("Category"),
                    Location = reader.GetString("Location"),
                    EntryFee = reader.GetDecimal("EntryFee"),
                    OpeningHours = reader.GetString("OpeningHours"),
                    OperatingDays = reader.IsDBNull(ordDays) || string.IsNullOrWhiteSpace(reader.GetString(ordDays))
                        ? "Mon,Tue,Wed,Thu,Fri,Sat,Sun"
                        : reader.GetString(ordDays),
                    Description = reader.IsDBNull(ordDesc) ? null : reader.GetString(ordDesc),
                    ImagePath = reader.IsDBNull(ordImg) ? null : reader.GetString(ordImg),
                    IsActive = reader.GetBoolean("IsActive"),
                    CreatedAt = reader.GetDateTime("CreatedAt"),
                    UpdatedAt = reader.IsDBNull(ordUpdated) ? null : reader.GetDateTime(ordUpdated)
                });
            }

            return list;
        }

        public async Task<bool> ExistsDuplicateActiveAsync(string name, string location, int? excludeDestinationId = null)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM `Destinations`
                WHERE `IsActive` = 1
                  AND LOWER(TRIM(`Name`)) = LOWER(TRIM(@Name))
                  AND LOWER(TRIM(`Location`)) = LOWER(TRIM(@Location))
                  AND (@ExcludeId IS NULL OR `DestinationId` <> @ExcludeId);";

            await using var conn = new MySqlConnection(DatabaseSettings.MySqlConnectionString);
            await conn.OpenAsync();

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@Location", location);
            cmd.Parameters.AddWithValue("@ExcludeId", excludeDestinationId.HasValue ? excludeDestinationId.Value : DBNull.Value);

            long count = Convert.ToInt64(await cmd.ExecuteScalarAsync());
            return count > 0;
        }

        public async Task<int> InsertAsync(Destination destination)
        {
            const string sql = @"
                INSERT INTO `Destinations`
                    (`Name`, `Category`, `Location`, `EntryFee`, `OpeningHours`, `OperatingDays`, `Description`, `ImagePath`, `IsActive`)
                VALUES
                    (@Name, @Category, @Location, @EntryFee, @OpeningHours, @OperatingDays, @Description, @ImagePath, 1);
                SELECT LAST_INSERT_ID();";

            await using var conn = new MySqlConnection(DatabaseSettings.MySqlConnectionString);
            await conn.OpenAsync();
            await EnsureOperatingDaysColumnAsync(conn);

            await using var cmd = new MySqlCommand(sql, conn);
            BindParameters(cmd, destination);

            return Convert.ToInt32(await cmd.ExecuteScalarAsync());
        }

        public async Task<bool> UpdateAsync(Destination destination)
        {
            const string sql = @"
                UPDATE `Destinations`
                SET `Name` = @Name,
                    `Category` = @Category,
                    `Location` = @Location,
                    `EntryFee` = @EntryFee,
                    `OpeningHours` = @OpeningHours,
                    `OperatingDays` = @OperatingDays,
                    `Description` = @Description,
                    `ImagePath` = @ImagePath
                WHERE `DestinationId` = @DestinationId AND `IsActive` = 1;";

            await using var conn = new MySqlConnection(DatabaseSettings.MySqlConnectionString);
            await conn.OpenAsync();
            await EnsureOperatingDaysColumnAsync(conn);

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@DestinationId", destination.DestinationId);
            BindParameters(cmd, destination);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> SoftDeleteAsync(int destinationId)
        {
            const string sql = @"
                UPDATE `Destinations`
                SET `IsActive` = 0
                WHERE `DestinationId` = @DestinationId;";

            await using var conn = new MySqlConnection(DatabaseSettings.MySqlConnectionString);
            await conn.OpenAsync();

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@DestinationId", destinationId);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        private static void BindParameters(MySqlCommand cmd, Destination destination)
        {
            cmd.Parameters.AddWithValue("@Name", destination.Name.Trim());
            cmd.Parameters.AddWithValue("@Category", destination.Category.Trim());
            cmd.Parameters.AddWithValue("@Location", destination.Location.Trim());
            cmd.Parameters.AddWithValue("@EntryFee", destination.EntryFee);
            cmd.Parameters.AddWithValue("@OpeningHours", destination.OpeningHours.Trim());
            cmd.Parameters.AddWithValue("@OperatingDays",
                string.IsNullOrWhiteSpace(destination.OperatingDays)
                    ? "Mon,Tue,Wed,Thu,Fri,Sat,Sun"
                    : destination.OperatingDays.Trim());
            cmd.Parameters.AddWithValue("@Description",
                string.IsNullOrWhiteSpace(destination.Description) ? DBNull.Value : destination.Description.Trim());
            cmd.Parameters.AddWithValue("@ImagePath",
                string.IsNullOrWhiteSpace(destination.ImagePath) ? DBNull.Value : destination.ImagePath.Trim());
        }
    }
}
