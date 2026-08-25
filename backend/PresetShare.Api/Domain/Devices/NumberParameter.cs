namespace PresetShare.Api.Domain.Devices
{
    public class NumberParameter : DeviceParameter
    {
        public double MinValue { get; set; }

        public double MaxValue { get; set; }

        public double DefaultValue { get; set; }

        public double Step { get; set; } = 0.1;

        public NumberParameterUnit Unit { get; set; }
    }
}
