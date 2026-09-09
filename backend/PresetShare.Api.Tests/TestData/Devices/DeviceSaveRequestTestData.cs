using PresetShare.Api.Application.Devices.DTO;

namespace PresetShare.Api.Tests.TestData.Devices
{
    public sealed class DeviceSaveRequestTestData
    {
        public static DeviceSaveRequest CreateValidDeviceSaveRequest()
        {
            return new DeviceSaveRequest(
            Brand: "Boss",
            Model: "DS-1",
            Description: "Classic distortion pedal.",
            Type: "Distortion",
            FormFactor: "Stompbox",
            Parameters:
            [
                new NumberParameterSaveRequest(
                    Key: "level",
                    Name: "Level",
                    MinValue: 0,
                    MaxValue: 10,
                    DefaultValue: 5,
                    Step: 0.1,
                    Unit: "None"),

                new NumberParameterSaveRequest(
                    Key: "tone",
                    Name: "Tone",
                    MinValue: 0,
                    MaxValue: 10,
                    DefaultValue: 5,
                    Step: 0.1,
                    Unit: "None"),

                new NumberParameterSaveRequest(
                    Key: "distortion",
                    Name: "Distortion",
                    MinValue: 0,
                    MaxValue: 10,
                    DefaultValue: 6,
                    Step: 0.1,
                    Unit: "None"),

                new EnumParameterSaveRequest(
                    Key: "mode",
                    Name: "Mode",
                    Options: ["Standard", "Modified"],
                    DefaultValue: "Standard"),

                new BoolParameterSaveRequest(
                    Key: "enabled",
                    Name: "Enabled",
                    DefaultValue: true,
                    TrueLabel: "On",
                    FalseLabel: "Off")
            ]);
        }

        public static DeviceSaveRequest CreateDeviceSaveRequestEmptyParameters(
            string brand = "test-brand",
            string model = "test-model",
            string description = "test-description",
            string type = "Distortion",
            string formFactor = "Stompbox")
        {
            return new DeviceSaveRequest(
                Brand: brand,
                Model: model,
                Description: description,
                Type: type,
                FormFactor: formFactor,
                Parameters: new List<DeviceParameterSaveRequest>()
            );
        }
    }
}
