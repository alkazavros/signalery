using PresetShare.Api.Application.Presets.DTO;
using PresetShare.Api.Application.Presets.Models;
using PresetShare.Api.Domain.Presets;

namespace PresetShare.Api.Tests.TestData.Presets
{
    public sealed class PresetTestData
    {
        public const string PresetId = "66b35e32d80deea2a07f0f10";
        public const string UserId = "test-user-id";
        public const string ExistingDeviceId = "669f1b4c8f9a2a0012345678";
        public const string SecondExistingDeviceId = "669f1b4c8f9a2a0012345679";
        public const string PresetDeviceId = "11111111-1111-1111-1111-111111111111";
        public const string SecondPresetDeviceId = "22222222-2222-2222-2222-222222222222";

        public static PublicPresetQueryParameters CreatePublicQueryParameters(
        string? search = null,
        string? tag = null,
        string? deviceId = null,
        string? userId = null,
        int pageNumber = 1,
        int pageSize = 20,
        string? sortBy = "LastUpdatedAt",
        bool sortDescending = true) => new()
        {
            Search = search,
            Tag = tag,
            DeviceId = deviceId,
            UserId = userId,
            PageNumber = pageNumber,
            PageSize = pageSize,
            SortBy = sortBy,
            SortDescending = sortDescending
        };

        public static MyPresetQueryParameters CreateMyQueryParameters(
            string? search = null,
            string? tag = null,
            string? deviceId = null,
            bool? isPublished = null,
            int pageNumber = 1,
            int pageSize = 20,
            string? sortBy = "LastUpdatedAt",
            bool sortDescending = true) => new()
            {
                Search = search,
                Tag = tag,
                DeviceId = deviceId,
                IsPublished = isPublished,
                PageNumber = pageNumber,
                PageSize = pageSize,
                SortBy = sortBy,
                SortDescending = sortDescending
            };

        public static AdminPresetQueryParameters CreateAdminQueryParameters(
            string? search = null,
            string? tag = null,
            string? deviceId = null,
            string? userId = null,
            bool? isPublished = null,
            int pageNumber = 1,
            int pageSize = 20,
            string? sortBy = "LastUpdatedAt",
            bool sortDescending = true) => new()
            {
                Search = search,
                Tag = tag,
                DeviceId = deviceId,
                UserId = userId,
                IsPublished = isPublished,
                PageNumber = pageNumber,
                PageSize = pageSize,
                SortBy = sortBy,
                SortDescending = sortDescending
            };

        public static PresetFilterCriteria CreateFilterCriteria(
            string? search = null,
            string? deviceId = null,
            string? userId = null,
            bool? isPublished = null,
            string? tag = null,
            string? sortBy = "LastUpdatedAt",
            bool sortDescending = true,
            int skip = 0,
            int take = 20) => new(
                Search: search,
                DeviceId: deviceId,
                UserId: userId,
                IsPublished: isPublished,
                Tag: tag,
                SortBy: sortBy,
                SortDescending: sortDescending,
                Skip: skip,
                Take: take
            );

        public static Preset CreateValidPreset()
        {
            var now = DateTime.UtcNow;

            return new Preset
            {
                Id = PresetId,
                UserId = UserId,
                Name = "Ambient Delay Preset",
                Description = "Simple ambient preset with delay and modulation.",
                IsPublished = true,
                Devices =
                [
                    CreateValidPresetDevice()
                ],
                CreatedAt = now,
                LastUpdatedAt = now,
                Tags = ["ambient", "delay", "test"]
            };
        }

        public static Preset CreateValidPresetWithoutTags()
        {
            var preset = CreateValidPreset();

            preset.Tags = [];

            return preset;
        }

        public static Preset CreateValidPresetWithTwoDevices()
        {
            var preset = CreateValidPreset();

            preset.Devices =
            [
                CreateValidPresetDevice(),
                CreateSecondValidPresetDevice()
            ];

            return preset;
        }

        public static PresetDevice CreateValidPresetDevice()
        {
            return new PresetDevice
            {
                Id = PresetDeviceId,
                DeviceId = ExistingDeviceId,
                Position = 0,
                Values =
                [
                    new NumberParameterValue
                    {
                        Key = "time",
                        Value = 620
                    },

                    new NumberParameterValue
                    {
                        Key = "feedback",
                        Value = 55
                    },

                    new NumberParameterValue
                    {
                        Key = "mix",
                        Value = 32
                    },

                    new EnumParameterValue
                    {
                        Key = "mode",
                        Value = "Tape"
                    },

                    new BoolParameterValue
                    {
                        Key = "enabled",
                        Value = true
                    }
                ]
            };
        }

        public static PresetDevice CreateSecondValidPresetDevice()
        {
            return new PresetDevice
            {
                Id = SecondPresetDeviceId,
                DeviceId = SecondExistingDeviceId,
                Position = 1,
                Values =
                [
                    new NumberParameterValue
                {
                    Key = "depth",
                    Value = 45
                },

                new NumberParameterValue
                {
                    Key = "rate",
                    Value = 2.5
                },

                new BoolParameterValue
                {
                    Key = "enabled",
                    Value = true
                }
                ]
            };
        }
    }
}
