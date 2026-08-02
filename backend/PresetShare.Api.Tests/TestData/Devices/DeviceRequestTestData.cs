using PresetShare.Api.Application.Devices.DTO;

namespace PresetShare.Api.Tests.TestData.Devices
{
    public sealed class DeviceRequestTestData
    {
        public static DeviceCreateRequest CreateValidDeviceCreateRequest()
        {
            return new DeviceCreateRequest(
            Brand: "Boss",
            Model: "DS-1",
            Description: "Classic distortion pedal.",
            Type: "Distortion",
            FormFactor: "Stompbox",
            Parameters:
            [
                new NumberParameterCreateRequest(
                    Key: "level",
                    Name: "Level",
                    MinValue: 0,
                    MaxValue: 10,
                    DefaultValue: 5,
                    Step: 0.1,
                    Unit: "None"),

                new NumberParameterCreateRequest(
                    Key: "tone",
                    Name: "Tone",
                    MinValue: 0,
                    MaxValue: 10,
                    DefaultValue: 5,
                    Step: 0.1,
                    Unit: "None"),

                new NumberParameterCreateRequest(
                    Key: "distortion",
                    Name: "Distortion",
                    MinValue: 0,
                    MaxValue: 10,
                    DefaultValue: 6,
                    Step: 0.1,
                    Unit: "None"),

                new EnumParameterCreateRequest(
                    Key: "mode",
                    Name: "Mode",
                    Options: ["Standard", "Modified"],
                    DefaultValue: "Standard"),

                new BoolParameterCreateRequest(
                    Key: "enabled",
                    Name: "Enabled",
                    DefaultValue: true,
                    TrueLabel: "On",
                    FalseLabel: "Off")
            ]);
        }

        public static DeviceCreateRequest CreateDeviceRequestEmptyParameters(
            string brand = "test-brand",
            string model = "test-model",
            string description = "test-description",
            string type = "Distortion",
            string formFactor = "Stompbox")
        {
            return new DeviceCreateRequest(
                Brand: brand,
                Model: model,
                Description: description,
                Type: type,
                FormFactor: formFactor,
                Parameters: new List<DeviceParameterCreateRequest>()
            );
        }
    }
}
