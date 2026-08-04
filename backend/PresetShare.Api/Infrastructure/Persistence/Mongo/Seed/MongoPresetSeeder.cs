using PresetShare.Api.Application.Presets.Interfaces;
using PresetShare.Api.Domain.Presets;

namespace PresetShare.Api.Infrastructure.Persistence.Mongo.Seed
{
    public class MongoPresetSeeder
    {
        public const string SeedingPresetId = "6a71d767e48ec0194c5c5faf";

        private readonly IPresetRepository _presetRepository;

        public MongoPresetSeeder(IPresetRepository presetRepository)
        {
            _presetRepository = presetRepository;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            var existingPresets = await _presetRepository.GetAllAsync(cancellationToken);
            if (existingPresets.Count != 0) return;

            var preset = CreateSeedingPreset();
            await _presetRepository.AddAsync(preset, cancellationToken);
        }

        private static Preset CreateSeedingPreset()
        {
            var now = DateTime.UtcNow;

            return new Preset
            {
                Id = SeedingPresetId,
                UserId = "seed-user-id",
                Name = "Studio Compressor Preset",
                Description = "Simple studio compressor preset for the vocal processing.",
                IsPublished = true,
                CreatedAt = now,
                LastUpdatedAt = now,
                Tags = ["studio", "vocal", "compressor"],
                Devices =
                [
                    new PresetDevice
                    {
                        Id = Guid.NewGuid().ToString(),
                        DeviceId = MongoDeviceSeeder.SeedingDeviceId,
                        Position = 0,
                        Values =
                        [
                            new EnumParameterValue
                            {
                                Key = "ratio",
                                Value = "8:1"
                            },
                            new NumberParameterValue
                            {
                                Key = "attack",
                                Value = 8.5
                            },
                            new BoolParameterValue
                            {
                                Key = "enabled",
                                Value = true
                            }
                        ]
                    }
                ]
            };
        }
    }
}
