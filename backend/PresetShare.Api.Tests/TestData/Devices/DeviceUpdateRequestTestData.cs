using PresetShare.Api.Application.Devices.DTO;

namespace PresetShare.Api.Tests.TestData.Devices
{
    public static class DeviceUpdateRequestTestData
    {
        public static DeviceUpdateRequest CreateValidUpdateRequest()
        {
            return new DeviceUpdateRequest(
                Brand: "Boss",
                Model: "DD-8",
                Description: "Compact digital delay pedal.",
                Type: "Delay",
                FormFactor: "Stompbox",
                Parameters:
                [
                    new NumberParameterUpdateRequest(
                    Key: "time",
                    Name: "Time",
                    MinValue: 1,
                    MaxValue: 800,
                    Step: 1,
                    DefaultValue: 400,
                    Unit: "Millisecond"),

                new NumberParameterUpdateRequest(
                    Key: "feedback",
                    Name: "Feedback",
                    MinValue: 0,
                    MaxValue: 100,
                    Step: 1,
                    DefaultValue: 35,
                    Unit: "Percent"),

                new EnumParameterUpdateRequest(
                    Key: "mode",
                    Name: "Mode",
                    Options: ["Standard", "Analog", "Tape"],
                    DefaultValue: "Standard"),

                new BoolParameterUpdateRequest(
                    Key: "enabled",
                    Name: "Enabled",
                    DefaultValue: true,
                    TrueLabel: "On",
                    FalseLabel: "Off")
                ]);
        }
    }
}
