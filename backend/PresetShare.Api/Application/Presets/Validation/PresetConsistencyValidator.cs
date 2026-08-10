using FluentValidation.Results;
using PresetShare.Api.Application.Devices.Interfaces;
using PresetShare.Api.Application.Presets.DTO;
using PresetShare.Api.Application.Presets.Interfaces;
using PresetShare.Api.Domain.Devices;

namespace PresetShare.Api.Application.Presets.Validation
{
    public sealed class PresetConsistencyValidator : IPresetConsistencyValidator
    {
        private readonly IDeviceRepository _deviceRepository;

        public PresetConsistencyValidator(IDeviceRepository deviceRepository)
        {
            _deviceRepository = deviceRepository;
        }

        public async Task ValidateAsync(PresetCreateRequest request, CancellationToken cancellationToken = default)
        {
            var deviceIds = request.Devices
                .Select(device => device.DeviceId)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var catalogDevices = await _deviceRepository.GetByIdsAsync(deviceIds, cancellationToken);

            var catalogDevicesById = catalogDevices
                .DistinctBy(device => device.Id, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    device => device.Id,
                    StringComparer.OrdinalIgnoreCase
                );

            var parametersByDeviceAndKey = catalogDevices
                .ToDictionary(
                    device => device.Id,
                    device => device.Parameters
                        .DistinctBy(parameter => parameter.Key, StringComparer.OrdinalIgnoreCase)
                        .ToDictionary(
                            parameter => parameter.Key,
                            StringComparer.OrdinalIgnoreCase
                        ),
                        StringComparer.OrdinalIgnoreCase);

            var failures = new List<ValidationFailure>();
            var presetDevices = request.Devices.ToList();

            for (int deviceIndex = 0; deviceIndex < presetDevices.Count; deviceIndex++)
            {
                var presetDevice = presetDevices[deviceIndex];
                if (!catalogDevicesById.TryGetValue(presetDevice.DeviceId, out var catalogDevice))
                {
                    failures.Add(new ValidationFailure(
                        $"Devices[{deviceIndex}].DeviceId",
                        $"Device with id '{presetDevice.DeviceId}' does not exist."));

                    continue;
                }

                var catalogParametersByKey = parametersByDeviceAndKey[catalogDevice.Id];

                ValidateDeviceValues(
                    presetDevice,
                    catalogParametersByKey,
                    deviceIndex,
                    failures);
            }

            if (failures.Count > 0 )
            {
                throw new FluentValidation.ValidationException(failures);
            }
        }

        private static void ValidateDeviceValues(
            PresetDeviceCreateRequest presetDevice, 
            IReadOnlyDictionary<string, DeviceParameter> catalogParameters,
            int deviceIndex,
            List<ValidationFailure> failures)
        {
            var values = presetDevice.Values.ToList();

            for (int valueIndex = 0; valueIndex < values.Count; valueIndex++)
            {
                var value = values[valueIndex];
                if (!catalogParameters.TryGetValue(value.Key, out var catalogParameter))
                {
                    failures.Add(new ValidationFailure(
                        $"Devices[{deviceIndex}].Values[{valueIndex}].Key",
                        $"Parameter with key '{value.Key}' does not exist for device '{presetDevice.DeviceId}'."));

                    continue;
                }

                ValidateValue(
                    value,
                    catalogParameter,
                    deviceIndex,
                    valueIndex,
                    failures);
            }
        }

        private static void ValidateValue(
            ParameterValueCreateRequest parameterValue, 
            DeviceParameter catalogParameter,
            int deviceIndex,
            int valueIndex,
            List<ValidationFailure> failures
            )
        {
            switch (parameterValue,  catalogParameter)
            {
                case (NumberParameterValueCreateRequest numberValue, NumberParameter numberParameter):
                    ValidateNumberValue(numberValue, numberParameter, deviceIndex, valueIndex, failures);
                    break;

                case (EnumParameterValueCreateRequest enumValue, EnumParameter enumParameter):
                    ValidateEnumValue(enumValue, enumParameter, deviceIndex, valueIndex, failures);
                    break;

                case (BoolParameterValueCreateRequest, BoolParameter):
                    break;

                default:
                    failures.Add(new ValidationFailure(
                        $"Devices[{deviceIndex}].Values[{valueIndex}]",
                        $"Parameter '{parameterValue.Key}' has invalid value type for catalog parameter type '{catalogParameter.GetType().Name}'."));
                    break;
            }
        }

        private static void ValidateNumberValue(
            NumberParameterValueCreateRequest numberValue, 
            NumberParameter numberParameter, 
            int deviceIndex, 
            int valueIndex, 
            List<ValidationFailure> failures)
        {
            if (numberValue.Value < numberParameter.MinValue || 
                numberValue.Value > numberParameter.MaxValue)
            {
                failures.Add(new ValidationFailure(
                    $"Devices[{deviceIndex}].Values[{valueIndex}].Value",
                    $"Value for parameter '{numberValue.Key}' must be between {numberParameter.MinValue} " +
                    $"and {numberParameter.MaxValue}."));
            }
        }

        private static void ValidateEnumValue(
            EnumParameterValueCreateRequest enumValue, 
            EnumParameter enumParameter, 
            int deviceIndex, 
            int valueIndex, 
            List<ValidationFailure> failures)
        {
            if (!enumParameter.Options.Contains(enumValue.Value, StringComparer.OrdinalIgnoreCase))
            {
                failures.Add(new ValidationFailure(
                    $"Devices[{deviceIndex}].Values[{valueIndex}].Value",
                    $"Value '{enumValue.Value}' is not allowed for parameter '{enumParameter.Key}'."
                    ));
            }
        }
    }
}
