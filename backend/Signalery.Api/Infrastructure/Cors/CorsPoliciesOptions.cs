using System.ComponentModel.DataAnnotations;

namespace Signalery.Api.Infrastructure.Cors
{
    public class CorsPoliciesOptions
    {
        public const string SectionName = "Cors";

        [Required]
        public string[] AllowedOrigins { get; set; } = [];
    }
}
