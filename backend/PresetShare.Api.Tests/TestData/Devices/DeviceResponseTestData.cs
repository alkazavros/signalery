using PresetShare.Api.Application.Devices.DTO;

namespace PresetShare.Api.Tests.TestData.Devices
{
    public sealed class DeviceResponseTestData
    {
        public const string DeviceResponseTestId = "669f1b4c8f9a2a0012345678";

        public static DeviceResponse CreateValidDeviceResponse()
        {
            return new DeviceResponse(
                Id: "669f1b4c8f9a2a0012345678",
                Brand: "Boss",
                Model: "DS-1",
                Description: "Classic distortion pedal.",
                Type: "Distortion",
                FormFactor: "Stompbox",
                Parameters:
                [
                    new NumberParameterResponse(
                        Key: "level",
                        Name: "Level",
                        MinValue: 0,
                        MaxValue: 10,
                        DefaultValue: 5,
                        Step: 0.1,
                        Unit: "None"),

                    new NumberParameterResponse(
                        Key: "tone",
                        Name: "Tone",
                        MinValue: 0,
                        MaxValue: 10,
                        DefaultValue: 5,
                        Step: 0.1,
                        Unit: "None"),

                    new EnumParameterResponse(
                        Key: "mode",
                        Name: "Mode",
                        Options: ["Standard", "Modified"],
                        DefaultValue: "Standard"),

                    new BoolParameterResponse(
                        Key: "enabled",
                        Name: "Enabled",
                        DefaultValue: true,
                        TrueLabel: "On",
                        FalseLabel: "Off")
                ]
            );
        }

        public static DeviceResponse CreateDeviceResponseEmptyParameters(
            string id = "device-id",
            string brand = "test-brand",
            string model = "test-model",
            string description = "test-description",
            string type = "Distortion",
            string formFactor = "Stompbox")
        {
            return new DeviceResponse(
                Id: id,
                Brand: brand,
                Model: model,
                Description: description,
                Type: type,
                FormFactor: formFactor,
                Parameters: new List<DeviceParameterResponse>()
            );
        }
    }
}
