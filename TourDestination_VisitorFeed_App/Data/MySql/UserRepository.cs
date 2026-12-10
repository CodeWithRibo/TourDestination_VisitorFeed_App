using MySqlConnector;
using TourDestination_VisitorFeed_App.Config;
using TourDestination_VisitorFeed_App.Models;
using TourDestination_VisitorFeed_App.Services;

namespace TourDestination_VisitorFeed_App.Data.MySql
{
    public sealed class UserRepository
    {
        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            const string sql = @"
                SELECT `UserId`, `Username`, `PasswordHash`, `FullName`, `Role`, `CreatedAt`
                FROM `Users`
                WHERE `Username` = @Username
                LIMIT 1;";

            await using var conn = new MySqlConnection(DatabaseSettings.MySqlConnectionString);
            await conn.OpenAsync();

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Username", username.Trim());

            await using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null;

            string passwordHash = reader.GetString("PasswordHash");
            if (!PasswordHasher.VerifyPassword(password, passwordHash))
                return null;

            string roleStr = reader.GetString("Role");
            UserRole role = Enum.TryParse<UserRole>(roleStr, ignoreCase: true, out var parsedRole)
                ? parsedRole
                : UserRole.Visitor;

            return new User
            {
                UserId = reader.GetInt32("UserId"),
                Username = reader.GetString("Username"),
                PasswordHash = passwordHash,
                FullName = reader.GetString("FullName"),
                Role = role,
                CreatedAt = reader.GetDateTime("CreatedAt")
            };
        }

        public async Task<bool> UsernameExistsAsync(string username)
        {
            const string sql = "SELECT COUNT(*) FROM `Users` WHERE LOWER(TRIM(`Username`)) = LOWER(TRIM(@Username));";
            await using var conn = new MySqlConnection(DatabaseSettings.MySqlConnectionString);
            await conn.OpenAsync();

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Username", username.Trim());
            return Convert.ToInt64(await cmd.ExecuteScalarAsync()) > 0;
        }

        public async Task<User> RegisterVisitorAsync(string firstName, string lastName, string username, string contactNumber, string password)
        {
            string fullName = $"{firstName.Trim()} {lastName.Trim()}".Trim();
            string hash = PasswordHasher.HashPassword(password);

            const string sql = @"
                INSERT INTO `Users` (`Username`, `PasswordHash`, `FullName`, `ContactNumber`, `Role`)
                VALUES (@Username, @PasswordHash, @FullName, @ContactNumber, 'Visitor');
                SELECT LAST_INSERT_ID();";

            await using var conn = new MySqlConnection(DatabaseSettings.MySqlConnectionString);
            await conn.OpenAsync();
            await EnsureContactNumberColumnAsync(conn);

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Username", username.Trim());
            cmd.Parameters.AddWithValue("@PasswordHash", hash);
            cmd.Parameters.AddWithValue("@FullName", fullName);
            cmd.Parameters.AddWithValue("@ContactNumber", contactNumber.Trim());

            int userId = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            return new User
            {
                UserId = userId,
                Username = username.Trim(),
                PasswordHash = hash,
                FullName = fullName,
                ContactNumber = contactNumber.Trim(),
                Role = UserRole.Visitor,
                CreatedAt = DateTime.UtcNow
            };
        }

        private static async Task EnsureContactNumberColumnAsync(MySqlConnection conn)
        {
            const string checkSql = @"
                SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Users' AND COLUMN_NAME = 'ContactNumber';";

            await using var checkCmd = new MySqlCommand(checkSql, conn);
            if (Convert.ToInt64(await checkCmd.ExecuteScalarAsync()) == 0)
            {
                await using var alterCmd = new MySqlCommand(
                    "ALTER TABLE `Users` ADD COLUMN `ContactNumber` VARCHAR(30) NULL AFTER `FullName`;", conn);
                await alterCmd.ExecuteNonQueryAsync();
            }
        }
    }
}