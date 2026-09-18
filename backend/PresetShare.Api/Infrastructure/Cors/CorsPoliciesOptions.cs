using System.ComponentModel.DataAnnotations;

namespace PresetShare.Api.Infrastructure.Cors
{
    public class CorsPoliciesOptions
    {
        public const string SectionName = "Cors";

        [Required]
        [MinLength(1, ErrorMessage = "At least one allowed origin must be specified.")]
        public string[] AllowedOrigins { get; set; } = [];
    }
}
