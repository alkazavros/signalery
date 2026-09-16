using System.Globalization;
using FluentValidation;
using PresetShare.Api.Application.Auth.Interfaces;
using PresetShare.Api.Application.Auth.Services;
using PresetShare.Api.Application.Devices.Interfaces;
using PresetShare.Api.Application.Devices.Services;
using PresetShare.Api.Application.Devices.Validation.SaveRequestValidation;
using PresetShare.Api.Application.Presets.Interfaces;
using PresetShare.Api.Application.Presets.Services;
using PresetShare.Api.Application.Presets.Validation;

namespace PresetShare.Api.Extensions
{
    public static class ApplicationServicesExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IDeviceService, DeviceService>();

            services.AddScoped<IPresetService, PresetService>();

            services.AddScoped<IAuthService, AuthService>();

            services.AddScoped<IPresetConsistencyValidator, PresetConsistencyValidator>();

            services.AddValidatorsFromAssemblyContaining<DeviceSaveRequestValidator>();

            ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("en");

            return services;
        }
    }
}
