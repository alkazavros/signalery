using PresetShare.Api.ErrorHandling;

namespace PresetShare.Api.Extensions
{
    public static class ApiServicesExtensions
    {
        public static IServiceCollection AddApiServices(this IServiceCollection services)
        {
            services.AddProblemDetails();
            services.AddControllers();

            services.AddExceptionHandler<UnauthorizedExceptionHandler>();
            services.AddExceptionHandler<NotFoundExceptionHandler>();
            services.AddExceptionHandler<FluentValidationExceptionHandler>();
            services.AddExceptionHandler<ConflictExceptionHandler>();
            services.AddExceptionHandler<MongoExceptionHandler>();
            services.AddExceptionHandler<PostgresExceptionHandler>();
            services.AddExceptionHandler<ForbiddenExceptionHandler>();
            services.AddExceptionHandler<GlobalExceptionHandler>();

            return services;
        }
    }
}
