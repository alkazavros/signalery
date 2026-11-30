using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Signalery.Api.Domain.Devices;
using Signalery.Api.Domain.Presets;

namespace Signalery.Api.Infrastructure.Persistence.Mongo
{
    public class MongoDbContext
    {
        public IMongoCollection<Device> Devices { get; }

        public IMongoCollection<Preset> Presets { get; }

        public MongoDbContext(IMongoClient mongoClient, IOptions<MongoDbOptions> options)
        {
            var settings = options.Value;

            var db = mongoClient.GetDatabase(settings.DbName);

            Devices = db.GetCollection<Device>("devices");

            Presets = db.GetCollection<Preset>("presets");
        }
    }
}
