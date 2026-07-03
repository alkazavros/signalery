namespace PresetShare.Api.Domain.Devices
{
    /// <summary>
    /// Base definition for a configurable parameter supported by a device.
    /// Stores metadata, not a value from a user's preset.
    /// </summary>
    public abstract class DeviceParameter
    {
        /// <summary>
        /// Stable machine-readable identifier used in presets and API payloads.
        /// Example: "attack" or "lowCutFrequency".
        /// </summary>
        public string Key { get; set; } = null!;

        /// <summary>
        /// Display name shown to the user.
        /// </summary>
        public string Name { get; set; } = null!;
    }
}
