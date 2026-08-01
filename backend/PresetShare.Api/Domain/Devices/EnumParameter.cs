namespace PresetShare.Api.Domain.Devices
{
    /// <summary>
    /// Defines a device parameter that allows selecting one value
    /// from a predefined set of named options.
    /// Intended for device modes such as compression ratio e.g. "2:1" / "4:1" / "8:1"
    /// or switch positions such as "Clean" / "Drive", "Standard" / "Modified", 
    /// or "Vintage" / "Modern".
    /// </summary>
    public class EnumParameter : DeviceParameter
    {
        public List<string> Options { get; set; } = [];

        public string DefaultValue { get; set; } = null!;
    }
}
