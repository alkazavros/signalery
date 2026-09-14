using PresetShare.Api.Application.Devices.DTO;
using PresetShare.Api.Application.Devices.Models;
using PresetShare.Api.Domain.Devices;

namespace PresetShare.Api.Tests.TestData.Devices
{
    public sealed class DeviceTestData
    {
        public const string DeviceTestId = "669f1b4c8f9a2a0012345678";

        public static DeviceQueryParameters CreateQueryParameters(
                string? search = null,
                string? brand = null,
                string? model = null,
                string? type = null,
                string? formFactor = null,
                string? sortBy = "model",
                bool sortDescending = false,
                int pageNumber = 1,
                int pageSize = 20) => new(
                    Search: search,
                    Brand: brand,
                    Model: model,
                    Type: type,
                    FormFactor: formFactor,
                    SortBy: sortBy,
                    SortDescending: sortDescending,
                    PageNumber: pageNumber,
                    PageSize: pageSize
                );

        public static DeviceFilterCriteria CreateFilterCriteria(
            string? search = null,
            string? brand = null,
            string? model = null,
            DeviceType? type = null,
            DeviceFormFactor? formFactor = null,
            string? sortBy = "model",
            bool sortDescending = false,
            int skip = 0,
            int take = 20) => new(
                Search: search,
                Brand: brand,
                Model: model,
                Type: type,
                FormFactor: formFactor,
                SortBy: sortBy,
                SortDescending: sortDescending,
                Skip: skip,
                Take: take
            );

        public static Device CreateValidDevice()
        {
            return new Device
            {
                Id = "669f1b4c8f9a2a0012345678",
                Brand = "Boss",
                Model = "DS-1",
                Description = "Classic distortion pedal.",
                Type = DeviceType.Distortion,
                FormFactor = DeviceFormFactor.Stompbox,
                Parameters =
                [
                    new NumberParameter
                    {
                        Key = "level",
                        Name = "Level",
                        MinValue = 0,
                        MaxValue = 10,
                        DefaultValue = 5,
                        Step = 0.1,
                        Unit = NumberParameterUnit.None
                    },

                    new NumberParameter
                    {
                        Key = "tone",
                        Name = "Tone",
                        MinValue = 0,
                        MaxValue = 10,
                        DefaultValue = 5,
                        Step = 0.1,
                        Unit = NumberParameterUnit.None
                    },

                    new EnumParameter
                    {
                        Key = "mode",
                        Name = "Mode",
                        Options = ["Standard", "Modified"],
                        DefaultValue = "Standard"
                    },

                    new BoolParameter
                    {
                        Key = "enabled",
                        Name = "Enabled",
                        DefaultValue = true,
                        TrueLabel = "On",
                        FalseLabel = "Off"
                    }
                ]
            };
        }

        public static Device CreateDeviceEmptyParameters(
            string id = "device-id",
            string brand = "test-brand",
            string model = "test-model",
            string description = "test-description")
        {
            return new Device
            {
                Id = id,
                Brand = brand,
                Model = model,
                Description = description,
                Type = DeviceType.Distortion,
                FormFactor = DeviceFormFactor.Stompbox,
                Parameters = []
            };
        }
    }
}
