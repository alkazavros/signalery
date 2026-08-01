using PresetShare.Api.Application.Devices.Interfaces;
using PresetShare.Api.Domain.Devices;

namespace PresetShare.Api.Infrastructure.Persistence.Mongo.Seed
{
    public sealed class MongoDeviceSeeder
    {
        private readonly IDeviceRepository _repository;
        public MongoDeviceSeeder(IDeviceRepository repository)
        {
            _repository = repository;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            var existingDevices = await _repository.GetAllAsync(cancellationToken);
            if (existingDevices.Any()) return;

            var device = new Device
            {
                Brand = "UAD",
                Model = "1176LN",
                Type = DeviceType.Compressor,
                FormFactor = DeviceFormFactor.RackUnit,
                Description = "FET compressor",
                Parameters =
                    [
                        new EnumParameter
                        {
                            Key = "ratio",
                            Name = "Ratio",
                            Options = ["4:1", "8:1", "12:1", "20:1"],
                            DefaultValue = "4:1"
                        },
                        new NumberParameter
                        {
                            Key = "attack",
                            Name = "Attack",
                            MinValue = 0,
                            MaxValue = 10,
                            DefaultValue = 5,
                            Step = 0.1,
                            Unit = NumberParameterUnit.None,
                        },
                        new BoolParameter
                        {
                            Key = "enabled",
                            Name = "Enabled",
                            DefaultValue = true,
                            TrueLabel = "On",
                            FalseLabel = "Off"
                        }
                    ]
            };

            await _repository.AddAsync(device, cancellationToken);
        }
    }
}
