using System.ComponentModel.DataAnnotations;

namespace PresetShare.Api.Infrastructure.Auth
{
    public sealed class JwtOptions
    {
        public const string SectionName = "Jwt";

        [Required(ErrorMessage = "JWT secret key is required")]
        [MinLength(32, ErrorMessage = "JWT secret key must be at least 32 characters long")]
        public string SecretKey { get; set; } = null!;

        [Required(ErrorMessage = "JWT issuer is required")]
        public string Issuer { get; set; } = null!;

        [Required(ErrorMessage = "JWT audience is required")]
        public string Audience { get; set; } = null!;

        [Range(1, 1440, ErrorMessage = "Access token expiration must be between 1 and 1440 minutes")]
        public int AccessTokenExpirationMinutes { get; set; } = 60;
    }
}
