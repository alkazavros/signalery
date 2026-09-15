using MongoDB.Driver;
using PresetShare.Api.Domain.Devices;
using PresetShare.Api.Domain.Presets;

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
            await CreatePresetsIndexesAsync(cancellationToken);
        }

        private async Task CreateDevicesIndexesAsync(CancellationToken cancellationToken = default)
        {
            var builder = Builders<Device>.IndexKeys;

            var indexes = new List<CreateIndexModel<Device>>
            {
                new(
                    builder
                        .Ascending(device => device.Type)
                        .Ascending(device => device.FormFactor)
                        .Ascending(device => device.Model),
                    new CreateIndexOptions
                    {
                        Name = "idx_devices_type_formfactor_model"
                    }
                ),

                new(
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

        private async Task CreatePresetsIndexesAsync(CancellationToken cancellationToken = default)
        {
            var builder = Builders<Preset>.IndexKeys;

            var indexes = new List<CreateIndexModel<Preset>>
            {
                new(
                    builder
                        .Ascending(p => p.IsPublished)
                        .Descending(p => p.LastUpdatedAt),
                    new CreateIndexOptions
                    {
                        Name = "idx_presets_published_lastupdated"
                    }
                ),

                new(
                    builder
                        .Ascending(p => p.UserId)
                        .Ascending(p => p.IsPublished)
                        .Descending(p => p.LastUpdatedAt),
                    new CreateIndexOptions
                    {
                        Name = "idx_presets_user_published_lastupdated"
                    }
                ),

                new(
                    builder
                        .Ascending(p => p.IsPublished)
                        .Ascending($"{nameof(Preset.Devices)}.{nameof(PresetDevice.DeviceId)}")
                        .Descending(p => p.LastUpdatedAt),
                    new CreateIndexOptions
                    {
                        Name = "idx_presets_published_device_lastupdated"
                    }
                ),

                new(
                    builder
                        .Ascending(p => p.IsPublished)
                        .Ascending(p => p.Tags)
                        .Descending(p => p.LastUpdatedAt),
                    new CreateIndexOptions
                    {
                        Name = "idx_presets_published_tags_lastupdated"
                    }
                )
            };

            await _context.Presets.Indexes.CreateManyAsync(indexes, cancellationToken);
        }
    }
}
