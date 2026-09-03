namespace PresetShare.Api.Domain.Users
{
    public class User
    {
        public Guid Id { get; set; }

        public string Email { get; set; } = null!;

        public string UserName { get; set; } = null!;

        public string PasswordHash { get; set; } = null!;

        public string UserRole { get; set; } = UserRoles.User;

        public DateTime CreatedAt { get; set; }
    }
}
