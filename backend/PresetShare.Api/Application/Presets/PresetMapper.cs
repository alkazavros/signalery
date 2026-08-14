using PresetShare.Api.Application.Presets.DTO;
using PresetShare.Api.Domain.Presets;

namespace PresetShare.Api.Application.Presets
{
    public static class PresetMapper
    {
        public static PresetResponse ToPresetResponseDto(this Preset preset)
        {
            return new PresetResponse(
                Id: preset.Id,
                UserId: preset.UserId,
                Name: preset.Name,
                Description: preset.Description,
                IsPublished: preset.IsPublished,
                Devices: preset.Devices.Select(ToPresetDeviceResponseDto).ToList(),
                CreatedAt: preset.CreatedAt,
                LastUpdatedAt: preset.LastUpdatedAt,
                Tags: preset.Tags.ToList()
            );
        }

        public static PresetDeviceResponse ToPresetDeviceResponseDto(this PresetDevice presetDevice)
        {
            return new PresetDeviceResponse(
                Id: presetDevice.Id,
                DeviceId: presetDevice.DeviceId,
                Position: presetDevice.Position,
                Values: presetDevice.Values.Select(ToParameterValueResponseDto).ToList()
            );
        }

        public static ParameterValueResponse ToParameterValueResponseDto(this ParameterValue parameterValue)
        {
            return parameterValue switch
            {
                NumberParameterValue numberParameter => new NumberParameterValueResponse
                (
                    Key: numberParameter.Key,
                    Value: numberParameter.Value
                ),

                EnumParameterValue enumParameter => new EnumParameterValueResponse
                (
                    Key: enumParameter.Key,
                    Value: enumParameter.Value
                ),

                BoolParameterValue boolParameter => new BoolParameterValueResponse
                (
                    Key: boolParameter.Key,
                    Value: boolParameter.Value
                ),

                _ => throw new InvalidOperationException($"Unsupported parameter type: {parameterValue.GetType().Name}")
            };
        }

        public static Preset ToPreset(this PresetCreateRequest presetCreateRequest)
        {
            return new Preset
            {
                UserId = presetCreateRequest.UserId,
                Name = presetCreateRequest.Name,
                Description = presetCreateRequest.Description,
                IsPublished = presetCreateRequest.IsPublished,
                Devices = presetCreateRequest.Devices.Select(ToPresetDevice).ToList(),
                Tags = presetCreateRequest.Tags.ToList()
            };
        }

        public static PresetDevice ToPresetDevice(this PresetDeviceCreateRequest presetDeviceCreateRequest)
        {
            return new PresetDevice
            {
                DeviceId = presetDeviceCreateRequest.DeviceId,
                Position = presetDeviceCreateRequest.Position,
                Values = presetDeviceCreateRequest.Values.Select(ToParameterValue).ToList()
            };
        }

        public static ParameterValue ToParameterValue(this ParameterValueCreateRequest parameterValueCreateRequest)
        {
            return parameterValueCreateRequest switch
            {
                NumberParameterValueCreateRequest numberParameter => new NumberParameterValue
                {
                    Key = numberParameter.Key,
                    Value = numberParameter.Value
                },

                EnumParameterValueCreateRequest enumParameter => new EnumParameterValue
                {
                    Key = enumParameter.Key,
                    Value = enumParameter.Value
                },

                BoolParameterValueCreateRequest boolParameter => new BoolParameterValue
                {
                    Key = boolParameter.Key,
                    Value = boolParameter.Value
                },

                _ => throw new InvalidOperationException($"Unsupported parameter type: {parameterValueCreateRequest.GetType().Name}")
            };
        }

        public static Preset ToPreset(this PresetUpdateRequest presetUpdateRequest)
        {
            return new Preset
            {
                UserId = presetUpdateRequest.UserId,
                Name = presetUpdateRequest.Name,
                Description = presetUpdateRequest.Description,
                IsPublished = presetUpdateRequest.IsPublished,
                Devices = presetUpdateRequest.Devices.Select(ToPresetDevice).ToList(),
                Tags = presetUpdateRequest.Tags.ToList()
            };
        }

        public static PresetDevice ToPresetDevice(this PresetDeviceUpdateRequest presetDeviceUpdateRequest)
        {
            return new PresetDevice
            {
                DeviceId = presetDeviceUpdateRequest.DeviceId,
                Position = presetDeviceUpdateRequest.Position,
                Values = presetDeviceUpdateRequest.Values.Select(ToParameterValue).ToList()
            };
        }

        public static ParameterValue ToParameterValue(this ParameterValueUpdateRequest parameterValueUpdateRequest)
        {
            return parameterValueUpdateRequest switch
            {
                NumberParameterValueUpdateRequest numberParameter => new NumberParameterValue
                {
                    Key = numberParameter.Key,
                    Value = numberParameter.Value
                },

                EnumParameterValueUpdateRequest enumParameter => new EnumParameterValue
                {
                    Key = enumParameter.Key,
                    Value = enumParameter.Value
                },

                BoolParameterValueUpdateRequest boolParameter => new BoolParameterValue
                {
                    Key = boolParameter.Key,
                    Value = boolParameter.Value
                },

                _ => throw new InvalidOperationException($"Unsupported parameter type: {parameterValueUpdateRequest.GetType().Name}")
            };
        }
    }
}
