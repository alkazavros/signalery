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

        public async Task<IReadOnlyCollection<Preset>> GetAllPublicAsync(CancellationToken cancellationToken = default)
        {
            return await _presets
                .Find(preset => preset.IsPublished)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<Preset>> GetAllByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await _presets
                .Find(preset => preset.UserId == userId)
                .ToListAsync(cancellationToken);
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

        public async Task AddAsync(Preset preset, CancellationToken cancellationToken = default)
        {
            await _presets.InsertOneAsync(preset, cancellationToken: cancellationToken);
        }

        public async Task<bool> UpdateAsync(Preset preset, CancellationToken cancellationToken = default)
        {
            if (!ObjectId.TryParse(preset.Id, out _))
            {
                return false;
            }

            var filter = Builders<Preset>.Filter.Eq(p => p.Id, preset.Id);
            var result = await _presets.ReplaceOneAsync(
                filter,
                preset,
                new ReplaceOptions
                {
                    IsUpsert = false
                },
                cancellationToken
            );

            return result.MatchedCount > 0;
        }

        public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
        {
            if (!ObjectId.TryParse(id, out _))
            {
                return false;
            }

            var filter = Builders<Preset>.Filter.Eq(p => p.Id, id);
            var result = await _presets.DeleteOneAsync(
                filter,
                cancellationToken
            );

            return result.DeletedCount > 0;
        }

        public async Task<bool> SetPublicationStatusAsync(string id, bool isPublished, CancellationToken cancellationToken = default)
        {
            if (!ObjectId.TryParse(id, out _))
            {
                return false;
            }

            var filter = Builders<Preset>.Filter.Eq(p => p.Id, id);
            var update = Builders<Preset>.Update
                .Set(p => p.IsPublished, isPublished)
                .Set(p => p.LastUpdatedAt, DateTime.UtcNow);

            var result = await _presets.UpdateOneAsync(
                filter,
                update,
                cancellationToken: cancellationToken
            );

            return result.MatchedCount > 0;
        }
    }
}
