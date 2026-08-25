namespace PresetShare.Api.Domain.Devices
{
    /// <summary>
    /// Represents a catalog definition of an audio device.
    /// Stores device metadata and the supported parameter schema used
    /// when creating presets. User-selected parameter values are stored
    /// separately in preset data.
    /// </summary>
    public class Device
    {
        public string Id { get; set; } = null!;

        public string Brand { get; set; } = null!;

        public string Model { get; set; } = null!;

        public string? Description { get; set; }

        public DeviceType Type { get; set; }

        public DeviceFormFactor FormFactor { get; set; }

        public List<DeviceParameter> Parameters { get; set; } = [];
    }
}
