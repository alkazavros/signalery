using PresetShare.Api.Application.Devices.Interfaces;
using PresetShare.Api.Domain.Devices;

namespace PresetShare.Api.Infrastructure.Persistence.Mongo.Seed
{
    public sealed class MongoDeviceSeeder
    {
        public const string SeedingDeviceId = "669f1b4c8f9a2a0012345678";

        private readonly IDeviceRepository _deviceRepository;
        public MongoDeviceSeeder(IDeviceRepository deviceRepository)
        {
            _deviceRepository = deviceRepository;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            var existingDevices = await _deviceRepository.GetAllAsync(cancellationToken);
            if (existingDevices.Count != 0) return;

            var device = CreateSeedingDevice();
            await _deviceRepository.AddAsync(device, cancellationToken);
        }

        private static Device CreateSeedingDevice()
        {
            return new Device
            {
                Id = SeedingDeviceId,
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
        }
    }
}
