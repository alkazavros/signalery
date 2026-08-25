namespace PresetShare.Api.Infrastructure.Persistence.Mongo
{
    public sealed class MongoDbSettings
    {
        public const string SectionName = "MongoDb";

        public string ConnectionString { get; set; } = null!;

        public string DbName { get; set; } = null!;
    }
}
