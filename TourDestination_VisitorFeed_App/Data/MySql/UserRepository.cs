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
    }
}
