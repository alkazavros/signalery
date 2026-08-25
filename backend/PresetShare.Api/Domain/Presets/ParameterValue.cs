namespace PresetShare.Api.Domain.Presets
{
    /// <summary>
    /// Base class for a configured parameter value inside a chain device.
    /// The key should match a parameter key from the related catalog device definition.
    /// </summary>
    public abstract class ParameterValue
    {
        public string Key { get; set; } = null!;
    }

    public sealed class NumberParameterValue : ParameterValue
    {
        public double Value { get; set; }
    }

    public sealed class EnumParameterValue : ParameterValue
    {
        public string Value { get; set; } = null!;
    }

    public sealed class BoolParameterValue : ParameterValue
    {
        public bool Value { get; set; }
    }
}
