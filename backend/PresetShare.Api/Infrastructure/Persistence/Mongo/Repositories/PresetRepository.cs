using System.Text.RegularExpressions;
using MongoDB.Bson;
using MongoDB.Driver;
using PresetShare.Api.Application.Presets.Interfaces;
using PresetShare.Api.Application.Presets.Models;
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

        public async Task<(IReadOnlyCollection<Preset> items, long totalCount)> GetPagedAsync(
            PresetFilterCriteria criteria,
            CancellationToken cancellationToken = default)
        {
            var builder = Builders<Preset>.Filter;
            var filter = builder.Empty;

            if (!string.IsNullOrWhiteSpace(criteria.Search))
            {
                var safeSearchInput = Regex.Escape(criteria.Search);
                var regex = new BsonRegularExpression(safeSearchInput, "i");

                var searchFilter = builder.Or(
                    builder.Regex(preset => preset.Name, regex),
                    builder.Regex(preset => preset.Tags, regex));

                filter &= searchFilter;
            }

            if (!string.IsNullOrWhiteSpace(criteria.DeviceId))
            {
                if (!ObjectId.TryParse(criteria.DeviceId, out _))
                {
                    return (Array.Empty<Preset>(), 0);
                }

                filter &= Builders<Preset>.Filter.ElemMatch(
                    p => p.Devices,
                    d => d.DeviceId == criteria.DeviceId
                );
            }

            if (!string.IsNullOrWhiteSpace(criteria.UserId))
            {
                if (!Guid.TryParse(criteria.UserId, out _))
                {
                    return (Array.Empty<Preset>(), 0);
                }

                filter &= builder.Eq(preset => preset.UserId, criteria.UserId);
            }

            if (criteria.IsPublished is not null)
            {
                filter &= builder.Eq(preset => preset.IsPublished, criteria.IsPublished);
            }

            if (!string.IsNullOrWhiteSpace(criteria.Tag))
            {
                var safeTagInput = Regex.Escape(criteria.Tag);
                var regex = new BsonRegularExpression($"^{safeTagInput}$", "i");
                filter &= builder.Regex(preset => preset.Tags, regex);
            }

            var totalCount = await _presets.CountDocumentsAsync(filter, cancellationToken: cancellationToken);

            if (totalCount == 0)
            {
                return (Array.Empty<Preset>(), 0);
            }

            var sortOrder = (criteria.SortBy?.ToLowerInvariant(), criteria.SortDescending) switch
            {
                ("name", true) => Builders<Preset>.Sort.Descending(preset => preset.Name),
                ("name", false) => Builders<Preset>.Sort.Ascending(preset => preset.Name),

                ("createdat", true) => Builders<Preset>.Sort.Descending(preset => preset.CreatedAt),
                ("createdat", false) => Builders<Preset>.Sort.Ascending(preset => preset.CreatedAt),

                ("lastupdatedat", true) => Builders<Preset>.Sort.Descending(preset => preset.LastUpdatedAt),
                (_, true) => Builders<Preset>.Sort.Descending(preset => preset.LastUpdatedAt),
                _ => Builders<Preset>.Sort.Ascending(preset => preset.LastUpdatedAt)
            };

            var items = await _presets
                .Find(filter)
                .Sort(sortOrder)
                .Skip(criteria.Skip)
                .Limit(criteria.Take)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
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
