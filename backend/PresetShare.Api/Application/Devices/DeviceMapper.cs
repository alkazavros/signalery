using Microsoft.AspNetCore.DataProtection.KeyManagement;
using PresetShare.Api.Application.Devices.DTO;
using PresetShare.Api.Domain.Devices;
using System.Reflection.Metadata;
using System.Xml.Linq;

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
                device.Parameters.Select(ToDeviceParameterResponseDto).ToList()
            );
        }

        private static DeviceParameterResponse ToDeviceParameterResponseDto(this DeviceParameter deviceParameter)
        {
            return deviceParameter switch
            {
                NumberParameter numberParameter => new NumberParameterResponse
                (
                    Type: "number",
                    Key: numberParameter.Key,
                    Name: numberParameter.Name,
                    MinValue: numberParameter.MinValue,
                    MaxValue: numberParameter.MaxValue,
                    DefaultValue: numberParameter.DefaultValue,
                    Step: numberParameter.Step,
                    Unit: numberParameter.Unit
                ),

                EnumParameter enumParameter => new EnumParameterResponse
                (
                    Type: "enum",
                    Key: enumParameter.Key,
                    Name: enumParameter.Name,
                    Options: enumParameter.Options,
                    DefaultValue: enumParameter.DefaultValue
                ),

                BoolParameter boolParameter => new BoolParameterResponse
                (
                    Type: "boolean",
                    Key: boolParameter.Key,
                    Name: boolParameter.Name,
                    DefaultValue: boolParameter.DefaultValue,
                    TrueLabel: boolParameter.TrueLabel,
                    FalseLabel: boolParameter.FalseLabel
                ),

                _ => throw new InvalidOperationException($"Unsupported parameter type: {deviceParameter.GetType().Name}")
            };
        }
    }
}
