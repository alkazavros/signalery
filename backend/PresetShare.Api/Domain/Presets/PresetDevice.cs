namespace PresetShare.Api.Domain.Presets
{
    /// <summary>
    /// Represents a concrete device instance inside a preset chain.
    /// Multiple chain devices may reference the same catalog device but have different settings.
    /// </summary>
    public class PresetDevice
    {
        public string Id { get; set; } = null!;

        public string DeviceId { get; set; } = null!;

        public int Position { get; set; }

        public List<ParameterValue> Values { get; set; } = [];
    }
}
