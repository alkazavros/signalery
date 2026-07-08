using Microsoft.Extensions.Options;
using MongoDB.Driver;
using PresetShare.Api.Domain.Devices;

namespace PresetShare.Api.Infrastructure.Persistence.Mongo
{
    public class MongoDbContext
    {
        public IMongoCollection<Device> Devices { get; }

        public MongoDbContext(IMongoClient mongoClient, IOptions<MongoDbSettings> options)
        {
            var settings = options.Value;

            var db = mongoClient.GetDatabase(settings.DbName);

            Devices = db.GetCollection<Device>("devices");
        }
    }
}
