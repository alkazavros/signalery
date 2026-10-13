using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using MongoDB.Driver;
using PresetShare.Api.Domain.Devices;

namespace PresetShare.Api.Infrastructure.Persistence.Mongo.Seed
{
    public sealed class MongoDeviceCatalogSeeder
    {
        private readonly IMongoCollection<Device> _devices;
        private readonly IHostEnvironment _env;
        private readonly ILogger<MongoDeviceCatalogSeeder> _logger;

        public MongoDeviceCatalogSeeder(
            MongoDbContext context,
            IHostEnvironment env,
            ILogger<MongoDeviceCatalogSeeder> logger)
        {
            _devices = context.Devices;
            _env = env;
            _logger = logger;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            var filePath = Path.Combine(
                _env.ContentRootPath,
                "Infrastructure", "Persistence", "Mongo", "Seed", "Data", "devices.catalog.json");

            if (!File.Exists(filePath))
            {
                _logger.LogWarning("Device catalog seed file not found at path: {Path}", filePath);
                return;
            }

            var json = await File.ReadAllTextAsync(filePath, cancellationToken);

            var devices = JsonSerializer.Deserialize<List<Device>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters =
                {
                    new JsonStringEnumConverter()
                },
                TypeInfoResolver = new DefaultJsonTypeInfoResolver
                {
                    Modifiers = {
                        typeInfo =>
                        {
                            if (typeInfo.Type == typeof(DeviceParameter))
                            {
                                typeInfo.PolymorphismOptions = new JsonPolymorphismOptions
                                {
                                    TypeDiscriminatorPropertyName = "type",
                                    DerivedTypes =
                                    {
                                        new JsonDerivedType(typeof(NumberParameter), "number"),
                                        new JsonDerivedType(typeof(BoolParameter), "boolean"),
                                        new JsonDerivedType(typeof(EnumParameter), "enum")
                                    }
                                };
                            }
                        }
                    }
                }
            });

            if (devices is null || devices.Count == 0)
            {
                return;
            }

            var devicesWriteModels = devices.Select(device =>
            {
                var filter = Builders<Device>.Filter.Eq(d => d.Id, device.Id);
                return new ReplaceOneModel<Device>(filter, device)
                {
                    IsUpsert = true
                };
            });

            var result = await _devices.BulkWriteAsync(devicesWriteModels, new BulkWriteOptions { IsOrdered = false }, cancellationToken);

            _logger.LogInformation(
                "Device catalog synced: {Upserts} inserted, {Modified} updated.",
                result.Upserts.Count,
                result.ModifiedCount);
        }
    }
}
