using PresetShare.Api.Application.Devices.DTO;
using PresetShare.Api.Domain.Devices;

namespace PresetShare.Api.Application.Devices
{
    public static class DeviceMapper
    {
        public static DeviceResponse ToDeviceResponseDto(this Device device)
        {
            return new DeviceResponse(
                device.Id,
                device.Brand,
                device.Model,
                device.Description,
                device.Type.ToString(),
                device.FormFactor.ToString(),
                device.Parameters.Select(ToDeviceParameterResponseDto).ToList()
            );
        }

        private static DeviceParameterResponse ToDeviceParameterResponseDto(this DeviceParameter deviceParameter)
        {
            return deviceParameter switch
            {
                NumberParameter numberParameter => new NumberParameterResponse
                (
                    Key: numberParameter.Key,
                    Name: numberParameter.Name,
                    MinValue: numberParameter.MinValue,
                    MaxValue: numberParameter.MaxValue,
                    DefaultValue: numberParameter.DefaultValue,
                    Step: numberParameter.Step,
                    Unit: numberParameter.Unit.ToString()
                ),

                EnumParameter enumParameter => new EnumParameterResponse
                (
                    Key: enumParameter.Key,
                    Name: enumParameter.Name,
                    Options: enumParameter.Options,
                    DefaultValue: enumParameter.DefaultValue
                ),

                BoolParameter boolParameter => new BoolParameterResponse
                (
                    Key: boolParameter.Key,
                    Name: boolParameter.Name,
                    DefaultValue: boolParameter.DefaultValue,
                    TrueLabel: boolParameter.TrueLabel,
                    FalseLabel: boolParameter.FalseLabel
                ),

                _ => throw new InvalidOperationException($"Unsupported parameter type: {deviceParameter.GetType().Name}")
            };
        }

        public static Device ToDevice(this DeviceSaveRequest deviceSaveRequest)
        {
            return new Device
            {
                Brand = deviceSaveRequest.Brand,
                Model = deviceSaveRequest.Model,
                Description = deviceSaveRequest.Description,
                Type = Enum.Parse<DeviceType>(deviceSaveRequest.Type),
                FormFactor = Enum.Parse<DeviceFormFactor>(deviceSaveRequest.FormFactor),
                Parameters = deviceSaveRequest.Parameters.Select(ToDeviceParameter).ToList()
            };
        }

        private static DeviceParameter ToDeviceParameter(this DeviceParameterSaveRequest deviceParameterSaveRequest)
        {
            return deviceParameterSaveRequest switch
            {
                NumberParameterSaveRequest numberParameter => new NumberParameter
                {
                    Key = numberParameter.Key,
                    Name = numberParameter.Name,
                    MaxValue = numberParameter.MaxValue,
                    MinValue = numberParameter.MinValue,
                    DefaultValue = numberParameter.DefaultValue,
                    Step = numberParameter.Step,
                    Unit = Enum.Parse<NumberParameterUnit>(numberParameter.Unit)
                },

                EnumParameterSaveRequest enumParameter => new EnumParameter
                {
                    Key = enumParameter.Key,
                    Name = enumParameter.Name,
                    Options = enumParameter.Options.ToList(),
                    DefaultValue = enumParameter.DefaultValue
                },

                BoolParameterSaveRequest boolParameter => new BoolParameter
                {
                    Key = boolParameter.Key,
                    Name = boolParameter.Name,
                    DefaultValue = boolParameter.DefaultValue,
                    TrueLabel = boolParameter.TrueLabel,
                    FalseLabel = boolParameter.FalseLabel
                },

                _ => throw new InvalidOperationException($"Unsupported parameter type: {deviceParameterSaveRequest.GetType().Name}")
            };
        }
    }
}
