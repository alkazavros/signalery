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

        public static Device ToDevice(this DeviceCreateRequest deviceCreateRequest)
        {
            return new Device
            {
                Brand = deviceCreateRequest.Brand,
                Model = deviceCreateRequest.Model,
                Description = deviceCreateRequest.Description,
                Type = Enum.Parse<DeviceType>(deviceCreateRequest.Type),
                FormFactor = Enum.Parse<DeviceFormFactor>(deviceCreateRequest.FormFactor),
                Parameters = deviceCreateRequest.Parameters.Select(ToDeviceParameter).ToList()
            };
        }

        private static DeviceParameter ToDeviceParameter(this DeviceParameterCreateRequest deviceParameterCreateRequest)
        {
            return deviceParameterCreateRequest switch
            {
                NumberParameterCreateRequest numberParameter => new NumberParameter
                {
                    Key = numberParameter.Key,
                    Name = numberParameter.Name,
                    MaxValue = numberParameter.MaxValue,
                    MinValue = numberParameter.MinValue,
                    DefaultValue = numberParameter.DefaultValue,
                    Step = numberParameter.Step,
                    Unit = Enum.Parse<NumberParameterUnit>(numberParameter.Unit) 
                },

                EnumParameterCreateRequest enumParameter => new EnumParameter
                {
                    Key = enumParameter.Key,
                    Name = enumParameter.Name,
                    Options = enumParameter.Options.ToList(),
                    DefaultValue = enumParameter.DefaultValue
                },

                BoolParameterCreateRequest boolParameter => new BoolParameter
                {
                    Key = boolParameter.Key,
                    Name = boolParameter.Name,
                    DefaultValue = boolParameter.DefaultValue,
                    TrueLabel = boolParameter.TrueLabel,
                    FalseLabel = boolParameter.FalseLabel
                },

                _ => throw new InvalidOperationException($"Unsupported parameter type: {deviceParameterCreateRequest.GetType().Name}")
            };
        }

        public static Device ToDevice(this DeviceUpdateRequest deviceUpdateRequest)
        {
            return new Device
            {
                Brand = deviceUpdateRequest.Brand,
                Model = deviceUpdateRequest.Model,
                Description = deviceUpdateRequest.Description,
                Type = Enum.Parse<DeviceType>(deviceUpdateRequest.Type),
                FormFactor = Enum.Parse<DeviceFormFactor>(deviceUpdateRequest.FormFactor),
                Parameters = deviceUpdateRequest.Parameters.Select(ToDeviceParameter).ToList()
            };
        }

        private static DeviceParameter ToDeviceParameter(this DeviceParameterUpdateRequest deviceParameterUpdateRequest)
        {
            return deviceParameterUpdateRequest switch
            {
                NumberParameterUpdateRequest numberParameter => new NumberParameter
                {
                    Key = numberParameter.Key,
                    Name = numberParameter.Name,
                    MaxValue = numberParameter.MaxValue,
                    MinValue = numberParameter.MinValue,
                    DefaultValue = numberParameter.DefaultValue,
                    Step = numberParameter.Step,
                    Unit = Enum.Parse<NumberParameterUnit>(numberParameter.Unit)
                },

                EnumParameterUpdateRequest enumParameter => new EnumParameter
                {
                    Key = enumParameter.Key,
                    Name = enumParameter.Name,
                    Options = enumParameter.Options.ToList(),
                    DefaultValue = enumParameter.DefaultValue
                },

                BoolParameterUpdateRequest boolParameter => new BoolParameter
                {
                    Key = boolParameter.Key,
                    Name = boolParameter.Name,
                    DefaultValue = boolParameter.DefaultValue,
                    TrueLabel = boolParameter.TrueLabel,
                    FalseLabel = boolParameter.FalseLabel
                },

                _ => throw new InvalidOperationException($"Unsupported parameter type: {deviceParameterUpdateRequest.GetType().Name}")
            };
        }
    }
}
