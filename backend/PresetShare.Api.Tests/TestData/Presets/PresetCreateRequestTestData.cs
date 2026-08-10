using PresetShare.Api.Application.Presets.DTO;

namespace PresetShare.Api.Tests.TestData.Presets
{
    public sealed class PresetCreateRequestTestData
    {
        public const string ExistingDeviceId = "669f1b4c8f9a2a0012345678";
        public const string SecondExistingDeviceId = "669f1b4c8f9a2a0012345679";
        public const string NonExistingDeviceId = "669f1b4c8f9a2a0012345680";
        public const string InvalidDeviceId = "invalid-device-id";
    
        public static PresetCreateRequest CreateValidRequest()
        {
            return new PresetCreateRequest(
                UserId: "test-user-id",
                Name: "Ambient Delay Preset",
                Description: "Simple ambient preset with delay and modulation.",
                IsPublished: true,
                Devices:
                [
                    CreateValidPresetDeviceRequest()
                ],
                Tags: ["ambient", "delay", "test"]);
        }
    
        public static PresetCreateRequest CreateValidRequestWithoutTags()
        {
            return new PresetCreateRequest(
                UserId: "test-user-id",
                Name: "Ambient Delay Preset",
                Description: "Preset without tags.",
                IsPublished: false,
                Devices:
                [
                    CreateValidPresetDeviceRequest()
                ],
                Tags: null);
        }
    
        public static PresetCreateRequest CreateValidRequestWithEmptyTags()
        {
            return CreateValidRequest() with
            {
                Tags = []
            };
        }
    
        public static PresetCreateRequest CreateRequestWithTwoDevices()
        {
            return new PresetCreateRequest(
                UserId: "test-user-id",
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
    
        public static PresetCreateRequest CreateRequestWithNonExistingDevice()
        {
            return CreateValidRequest() with
            {
                Devices =
                [
                    CreateValidPresetDeviceRequest(deviceId: NonExistingDeviceId)
                ]
            };
        }
    
        public static PresetCreateRequest CreateRequestWithInvalidDeviceId()
        {
            return CreateValidRequest() with
            {
                Devices =  
                [
                    CreateValidPresetDeviceRequest(deviceId: InvalidDeviceId)
                ]
            };
        }
    
        public static PresetCreateRequest CreateRequestWithDuplicatePositions()
        {
            return CreateValidRequest() with
            {
                Devices =
                [
                    CreateValidPresetDeviceRequest(position: 0),
                    CreateSecondValidPresetDeviceRequest(position: 0)
                ]
            };
        }
    
        public static PresetCreateRequest CreateRequestWithPositionGap()
        {
            return CreateValidRequest() with
            {
                Devices =
                [
                    CreateValidPresetDeviceRequest(position: 0),
                    CreateSecondValidPresetDeviceRequest(position: 2)
                ]
            };
        }
    
        public static PresetCreateRequest CreateRequestWithDuplicateValueKeys()
        {
            return CreateValidRequest() with
            {
                Devices =
                [
                    new PresetDeviceCreateRequest(
                        DeviceId: ExistingDeviceId,
                        Position: 0,
                        Values:
                        [
                            new NumberParameterValueCreateRequest(
                                Key: "time",
                                Value: 620),
    
                            new NumberParameterValueCreateRequest(
                                Key: "TIME",
                                Value: 500)
                        ])
                ]
            };
        }
    
        public static PresetCreateRequest CreateRequestWithUnknownParameterKey()
        {
            return CreateValidRequest() with
            {
                Devices =
                [
                    new PresetDeviceCreateRequest(
                        DeviceId: ExistingDeviceId,
                        Position: 0,
                        Values:
                        [
                            new NumberParameterValueCreateRequest(
                                Key: "unknown",
                                Value: 50)
                        ])
                ]
            };
        }
    
        public static PresetCreateRequest CreateRequestWithInvalidNumberRange()
        {
            return CreateValidRequest() with
            {
                Devices = 
                [
                    new PresetDeviceCreateRequest(
                        DeviceId: ExistingDeviceId,
                        Position: 0,
                        Values:
                        [
                            new NumberParameterValueCreateRequest(
                                Key: "time",
                                Value: 9999)
                        ])
                ]
            };
        }
    
        public static PresetCreateRequest CreateRequestWithInvalidEnumValue()
        {
            return CreateValidRequest() with
            {
                Devices =
                [
                    new PresetDeviceCreateRequest(
                        DeviceId: ExistingDeviceId,
                        Position: 0,
                        Values:
                        [
                            new EnumParameterValueCreateRequest(
                                Key: "mode",
                                Value: "InvalidMode")
                        ])
                ]
            };
        }
    
        public static PresetCreateRequest CreateRequestWithWrongParameterValueType()
        {
            return CreateValidRequest() with
            {
                Devices =
                [
                    new PresetDeviceCreateRequest(
                        DeviceId: ExistingDeviceId,
                        Position: 0,
                        Values:
                        [
                            new EnumParameterValueCreateRequest(
                                Key: "time",
                                Value: "Tape")
                        ])
                ]
            };
        }
    
        public static PresetDeviceCreateRequest CreateValidPresetDeviceRequest(
            string deviceId = ExistingDeviceId,
            int position = 0)
        {
            return new PresetDeviceCreateRequest(
                DeviceId: deviceId,
                Position: position,
                Values:
                [
                    new NumberParameterValueCreateRequest(
                        Key: "time",
                        Value: 620),
    
                    new NumberParameterValueCreateRequest(
                        Key: "feedback",
                        Value: 55),
    
                    new NumberParameterValueCreateRequest(
                        Key: "mix",
                        Value: 32),
    
                    new EnumParameterValueCreateRequest(
                        Key: "mode",
                        Value: "Tape"),
    
                    new BoolParameterValueCreateRequest(
                        Key: "enabled",
                        Value: true)
                ]);
        }
    
        public static PresetDeviceCreateRequest CreateSecondValidPresetDeviceRequest(
            string deviceId = SecondExistingDeviceId,
            int position = 1)
        {
            return new PresetDeviceCreateRequest(
                DeviceId: deviceId,
                Position: position,
                Values:
                [
                    new NumberParameterValueCreateRequest(
                        Key: "depth",
                        Value: 45),
    
                    new NumberParameterValueCreateRequest(
                        Key: "rate",
                        Value: 2.5),
    
                    new BoolParameterValueCreateRequest(
                        Key: "enabled",
                        Value: true)
                ]);
        }

        public static PresetCreateRequest CreateEmptyRequest() => new
        (
            UserId: "user-1",
            Name: "Preset",
            Description: null,
            IsPublished: true,
            Tags: Array.Empty<string>(),
            Devices: Array.Empty<PresetDeviceCreateRequest>()
        );
    }
}
