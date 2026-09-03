using System.ComponentModel.DataAnnotations;

namespace PresetShare.Api.Infrastructure.Persistence.Sql.Seed
{
    public sealed class AuthDbAdminSeederOptions
    {
        public const string SectionName = "AdminSeeder";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = null!;

        [Required]
        public string UserName { get; set; } = null!;
    }
}
