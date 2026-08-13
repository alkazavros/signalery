using MongoDB.Bson;
using MongoDB.Driver;
using PresetShare.Api.Application.Devices.Interfaces;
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
