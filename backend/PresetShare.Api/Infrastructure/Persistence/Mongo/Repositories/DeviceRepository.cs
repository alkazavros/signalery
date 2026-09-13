using System.Text.RegularExpressions;
using MongoDB.Bson;
using MongoDB.Driver;
using PresetShare.Api.Application.Devices.Interfaces;
using PresetShare.Api.Application.Devices.Models;
using PresetShare.Api.Domain.Devices;

namespace PresetShare.Api.Infrastructure.Persistence.Mongo.Repositories
{
    public sealed class DeviceRepository : IDeviceRepository
    {
        private readonly IMongoCollection<Device> _devices;
        public DeviceRepository(MongoDbContext context)
        {
            _devices = context.Devices;
        }

        public async Task AddAsync(Device device, CancellationToken cancellationToken = default)
        {
            await _devices.InsertOneAsync(device, null, cancellationToken);
        }

        public async Task<IReadOnlyCollection<Device>> GetAllAsync(CancellationToken cancellationToken = default)
            => await _devices
                .Find(FilterDefinition<Device>.Empty)
                .ToListAsync(cancellationToken);

        public async Task<(IReadOnlyCollection<Device> Items, long TotalCount)> GetPagedAsync(
            DeviceFilterCriteria criteria,
            CancellationToken cancellationToken = default)
        {
            var builder = Builders<Device>.Filter;
            var filter = builder.Empty;

            if (!string.IsNullOrWhiteSpace(criteria.Search))
            {
                var safeSearchInput = Regex.Escape(criteria.Search);
                var regex = new BsonRegularExpression(safeSearchInput, "i");

                var searchFilter = builder.Or(
                    builder.Regex(device => device.Brand, regex),
                    builder.Regex(device => device.Model, regex));

                filter &= searchFilter;
            }

            if (!string.IsNullOrWhiteSpace(criteria.Brand))
            {
                var safeBrandInput = Regex.Escape(criteria.Brand);
                var regex = new BsonRegularExpression($"^{safeBrandInput}$", "i");
                filter &= builder.Regex(device => device.Brand, regex);
            }

            if (!string.IsNullOrWhiteSpace(criteria.Model))
            {
                var safeModelInput = Regex.Escape(criteria.Model);
                var regex = new BsonRegularExpression($"^{safeModelInput}$", "i");
                filter &= builder.Regex(device => device.Model, regex);
            }

            if (criteria.Type is not null)
            {
                filter &= builder.Eq(device => device.Type, criteria.Type);
            }

            if (criteria.FormFactor is not null)
            {
                filter &= builder.Eq(device => device.FormFactor, criteria.FormFactor);
            }

            var totalCount = await _devices.CountDocumentsAsync(filter, cancellationToken: cancellationToken);

            var sortOrder = (criteria.SortBy?.ToLowerInvariant(), criteria.SortDescending) switch
            {
                ("model", true) => Builders<Device>.Sort.Descending(device => device.Model),

                ("brand", true) => Builders<Device>.Sort.Descending(device => device.Brand),
                ("brand", false) => Builders<Device>.Sort.Ascending(device => device.Brand),

                ("type", true) => Builders<Device>.Sort.Descending(device => device.Type),
                ("type", false) => Builders<Device>.Sort.Ascending(device => device.Type),

                ("formfactor", true) => Builders<Device>.Sort.Descending(device => device.FormFactor),
                ("formfactor", false) => Builders<Device>.Sort.Ascending(device => device.FormFactor),

                (_, true) => Builders<Device>.Sort.Descending(device => device.Model),
                _ => Builders<Device>.Sort.Ascending(device => device.Model)
            };

            var items = await _devices
                .Find(filter)
                .Sort(sortOrder)
                .Skip(criteria.Skip)
                .Limit(criteria.Take)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<Device?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            return await _devices
                .Find(device => device.Id == id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<Device>> GetByIdsAsync(
            IReadOnlyCollection<string> ids,
            CancellationToken cancellationToken = default)
        {
            if (ids is null || ids.Count == 0)
                return Array.Empty<Device>();

            var distinctIds = ids
                .Where(id => ObjectId.TryParse(id, out _))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (distinctIds.Count == 0)
                return Array.Empty<Device>();

            var filter = Builders<Device>.Filter.In(device => device.Id, distinctIds);

            return await _devices
                .Find(filter)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> UpdateAsync(Device device, CancellationToken cancellationToken = default)
        {
            if (!ObjectId.TryParse(device.Id, out _))
                return false;

            var filter = Builders<Device>.Filter.Eq(d => d.Id, device.Id);
            var result = await _devices
                .ReplaceOneAsync(
                    filter,
                    device,
                    new ReplaceOptions
                    {
                        IsUpsert = false
                    },
                    cancellationToken);

            return result.MatchedCount > 0;
        }

        public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
        {
            if (!ObjectId.TryParse(id, out _))
                return false;

            var filter = Builders<Device>.Filter.Eq(d => d.Id, id);
            var result = await _devices
                .DeleteOneAsync(
                    filter,
                    cancellationToken
                );

            return result.DeletedCount > 0;
        }
    }
}
