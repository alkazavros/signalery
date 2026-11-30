using System.Globalization;
using FluentValidation;
using Signalery.Api.Application.Auth.Interfaces;
using Signalery.Api.Application.Auth.Services;
using Signalery.Api.Application.Devices.Interfaces;
using Signalery.Api.Application.Devices.Services;
using Signalery.Api.Application.Devices.Validation.SaveRequestValidation;
using Signalery.Api.Application.Presets.Interfaces;
using Signalery.Api.Application.Presets.Services;
using Signalery.Api.Application.Presets.Validation;

namespace Signalery.Api.Extensions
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
