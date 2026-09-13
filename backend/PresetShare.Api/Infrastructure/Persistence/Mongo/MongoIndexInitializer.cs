using MongoDB.Driver;
using PresetShare.Api.Domain.Devices;

namespace PresetShare.Api.Infrastructure.Persistence.Mongo
{
    public class MongoIndexInitializer
    {
        private readonly MongoDbContext _context;
        public MongoIndexInitializer(MongoDbContext context)
        {
            _context = context;
        }

        public async Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            await CreateDevicesIndexesAsync(cancellationToken);
        }

        private async Task CreateDevicesIndexesAsync(CancellationToken cancellationToken = default)
        {
            var builder = Builders<Device>.IndexKeys;

            var indexes = new List<CreateIndexModel<Device>>
            {
                new CreateIndexModel<Device>(
                    builder
                        .Ascending(device => device.Type)
                        .Ascending(device => device.FormFactor)
                        .Ascending(device => device.Model),
                    new CreateIndexOptions
                    {
                        Name = "idx_devices_type_formfactor_model"
                    }
                ),

                new CreateIndexModel<Device>(
                    builder
                        .Ascending(device => device.Brand)
                        .Ascending(device => device.Model),
                    new CreateIndexOptions
                    {
                        Name = "idx_devices_brand_model"
                    }
                )
            };

            await _context.Devices.Indexes.CreateManyAsync(indexes, cancellationToken);
        }
    }
}
