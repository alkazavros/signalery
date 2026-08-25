namespace PresetShare.Api.Domain.Devices
{
    /// <summary>
    /// Defines a binary device parameter with two logical states.
    /// Intended for settings such as enabled/disabled, on/off, or active/bypass.
    /// Mode selectors with named alternatives, such as clean/drive or standard/modified,
    /// should be represented by <see cref="EnumParameter"/>.
    /// </summary>
    public class BoolParameter : DeviceParameter
    {
        public string TrueLabel { get; set; } = "On";

        public string FalseLabel { get; set; } = "Off";

        public bool DefaultValue { get; set; }
    }
}
