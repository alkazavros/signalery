using System.ComponentModel.DataAnnotations;

namespace PresetShare.Api.Infrastructure.Persistence.Mongo
{
    public sealed class MongoDbOptions
    {
        public const string SectionName = "MongoDb";

        [Required(ErrorMessage = "Connection string is required")]
        public string ConnectionString { get; set; } = null!;

        [Required(ErrorMessage = "Database name is required")]
        public string DbName { get; set; } = null!;
    }
}
