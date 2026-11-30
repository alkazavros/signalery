namespace PresetShare.Api.Extensions
{
    public static class PipelineExtensions
    {
        public static WebApplication UseApiPipeline(this WebApplication app)
        {
            app.UseExceptionHandler();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseForwardedHeaders();

            app.UseHttpsRedirection();

            app.UseApiCors();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            return app;
        }
    }
}
