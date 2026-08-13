using MongoDB.Bson;
using MongoDB.Driver;
using PresetShare.Api.Application.Presets.Interfaces;
using PresetShare.Api.Domain.Presets;

namespace PresetShare.Api.Infrastructure.Persistence.Mongo.Repositories
{
    public sealed class PresetRepository : IPresetRepository
    {
        private readonly IMongoCollection<Preset> _presets;

        public PresetRepository(MongoDbContext context)
        {
            _presets = context.Presets;
        }

        public async Task<IReadOnlyCollection<Preset>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _presets.Find(FilterDefinition<Preset>.Empty).ToListAsync(cancellationToken);
        }

        public async Task AddAsync(Preset preset, CancellationToken cancellationToken = default)
        {
            await _presets.InsertOneAsync(preset, cancellationToken: cancellationToken);
        }

        public async Task<Preset?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            return await _presets
                .Find(preset => preset.Id == id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<bool> ExistsByDeviceIdAsync(string deviceId, CancellationToken cancellationToken = default)
        {
            if (!ObjectId.TryParse(deviceId, out _))
                return false;

            return await _presets
                .Find(preset => preset.Devices.Any(device => device.DeviceId == deviceId))
                .AnyAsync(cancellationToken);
        }
    }
}
