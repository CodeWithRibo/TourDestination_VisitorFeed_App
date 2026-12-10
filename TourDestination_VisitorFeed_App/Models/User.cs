namespace TourDestination_VisitorFeed_App.Models
{
    public enum UserRole
    {
        Visitor,
        Admin
    }

    public sealed class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Visitor;
        public DateTime CreatedAt { get; set; }
        public string? ContactNumber { get; set; }

        public bool IsAdmin => Role == UserRole.Admin;
    }
}
