using PresetShare.Api.Application.Presets.DTO;

namespace PresetShare.Api.Tests.TestData.Presets
{
    public sealed class PresetSaveRequestTestData
    {
        public const string ExistingDeviceId = "669f1b4c8f9a2a0012345678";
        public const string SecondExistingDeviceId = "669f1b4c8f9a2a0012345679";
        public const string NonExistingDeviceId = "669f1b4c8f9a2a0012345680";
        public const string InvalidDeviceId = "invalid-device-id";

        public static PresetSaveRequest CreateValidPresetSaveRequest()
        {
            return new PresetSaveRequest(
                Name: "Ambient Delay Preset",
                Description: "Simple ambient preset with delay and modulation.",
                IsPublished: true,
                Devices:
                [
                    CreateValidPresetDeviceRequest()
                ],
                Tags: ["ambient", "delay", "test"]);
        }

        public static PresetSaveRequest CreateValidRequestWithoutTags()
        {
            return new PresetSaveRequest(
                Name: "Ambient Delay Preset",
                Description: "Preset without tags.",
                IsPublished: false,
                Devices:
                [
                    CreateValidPresetDeviceRequest()
                ],
                Tags: null);
        }

        public static PresetSaveRequest CreateValidRequestWithEmptyTags()
        {
            return CreateValidPresetSaveRequest() with
            {
                Tags = []
            };
        }

        public static PresetSaveRequest CreateRequestWithTwoDevices()
        {
            return new PresetSaveRequest(
                Name: "Two Device Preset",
                Description: "Preset with two configured devices.",
                IsPublished: true,
                Devices:
                [
                    CreateValidPresetDeviceRequest(position: 0),
                    CreateSecondValidPresetDeviceRequest(position: 1)
                ],
                Tags: ["multi-device", "test"]);
        }

        public static PresetSaveRequest CreateRequestWithNonExistingDevice()
        {
            return CreateValidPresetSaveRequest() with
            {
                Devices =
                [
                    CreateValidPresetDeviceRequest(deviceId: NonExistingDeviceId)
                ]
            };
        }

        public static PresetSaveRequest CreateRequestWithInvalidDeviceId()
        {
            return CreateValidPresetSaveRequest() with
            {
                Devices =
                [
                    CreateValidPresetDeviceRequest(deviceId: InvalidDeviceId)
                ]
            };
        }

        public static PresetSaveRequest CreateRequestWithDuplicatePositions()
        {
            return CreateValidPresetSaveRequest() with
            {
                Devices =
                [
                    CreateValidPresetDeviceRequest(position: 0),
                    CreateSecondValidPresetDeviceRequest(position: 0)
                ]
            };
        }

        public static PresetSaveRequest CreateRequestWithPositionGap()
        {
            return CreateValidPresetSaveRequest() with
            {
                Devices =
                [
                    CreateValidPresetDeviceRequest(position: 0),
                    CreateSecondValidPresetDeviceRequest(position: 2)
                ]
            };
        }

        public static PresetSaveRequest CreateRequestWithDuplicateValueKeys()
        {
            return CreateValidPresetSaveRequest() with
            {
                Devices =
                [
                    new PresetDeviceSaveRequest(
                        DeviceId: ExistingDeviceId,
                        Position: 0,
                        Values:
                        [
                            new NumberParameterValueSaveRequest(
                                Key: "time",
                                Value: 620),

                            new NumberParameterValueSaveRequest(
                                Key: "TIME",
                                Value: 500)
                        ])
                ]
            };
        }

        public static PresetSaveRequest CreateRequestWithUnknownParameterKey()
        {
            return CreateValidPresetSaveRequest() with
            {
                Devices =
                [
                    new PresetDeviceSaveRequest(
                        DeviceId: ExistingDeviceId,
                        Position: 0,
                        Values:
                        [
                            new NumberParameterValueSaveRequest(
                                Key: "unknown",
                                Value: 50)
                        ])
                ]
            };
        }

        public static PresetSaveRequest CreateRequestWithInvalidNumberRange()
        {
            return CreateValidPresetSaveRequest() with
            {
                Devices =
                [
                    new PresetDeviceSaveRequest(
                        DeviceId: ExistingDeviceId,
                        Position: 0,
                        Values:
                        [
                            new NumberParameterValueSaveRequest(
                                Key: "time",
                                Value: 9999)
                        ])
                ]
            };
        }

        public static PresetSaveRequest CreateRequestWithInvalidEnumValue()
        {
            return CreateValidPresetSaveRequest() with
            {
                Devices =
                [
                    new PresetDeviceSaveRequest(
                        DeviceId: ExistingDeviceId,
                        Position: 0,
                        Values:
                        [
                            new EnumParameterValueSaveRequest(
                                Key: "mode",
                                Value: "InvalidMode")
                        ])
                ]
            };
        }

        public static PresetSaveRequest CreateRequestWithWrongParameterValueType()
        {
            return CreateValidPresetSaveRequest() with
            {
                Devices =
                [
                    new PresetDeviceSaveRequest(
                        DeviceId: ExistingDeviceId,
                        Position: 0,
                        Values:
                        [
                            new EnumParameterValueSaveRequest(
                                Key: "time",
                                Value: "Tape")
                        ])
                ]
            };
        }

        public static PresetDeviceSaveRequest CreateValidPresetDeviceRequest(
            string deviceId = ExistingDeviceId,
            int position = 0)
        {
            return new PresetDeviceSaveRequest(
                DeviceId: deviceId,
                Position: position,
                Values:
                [
                    new NumberParameterValueSaveRequest(
                        Key: "time",
                        Value: 620),

                    new NumberParameterValueSaveRequest(
                        Key: "feedback",
                        Value: 55),

                    new NumberParameterValueSaveRequest(
                        Key: "mix",
                        Value: 32),

                    new EnumParameterValueSaveRequest(
                        Key: "mode",
                        Value: "Tape"),

                    new BoolParameterValueSaveRequest(
                        Key: "enabled",
                        Value: true)
                ]);
        }

        public static PresetDeviceSaveRequest CreateSecondValidPresetDeviceRequest(
            string deviceId = SecondExistingDeviceId,
            int position = 1)
        {
            return new PresetDeviceSaveRequest(
                DeviceId: deviceId,
                Position: position,
                Values:
                [
                    new NumberParameterValueSaveRequest(
                        Key: "depth",
                        Value: 45),

                    new NumberParameterValueSaveRequest(
                        Key: "rate",
                        Value: 2.5),

                    new BoolParameterValueSaveRequest(
                        Key: "enabled",
                        Value: true)
                ]);
        }

        public static PresetSaveRequest CreateEmptyPresetSaveRequest() => new
        (
            Name: "Preset",
            Description: null,
            IsPublished: true,
            Tags: Array.Empty<string>(),
            Devices: Array.Empty<PresetDeviceSaveRequest>()
        );
    }
}
