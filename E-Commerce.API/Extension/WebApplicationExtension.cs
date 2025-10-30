using Domain.Contracts;

namespace E_Commerce.API.Extension
{
    public static class WebApplicationExtension
    {
        public static async Task<WebApplication>SeedDatabaseAsync (this WebApplication app) 
        {
            using var Scope = app.Services.CreateScope();

            var objOFDataSeeding = Scope.ServiceProvider.GetRequiredService<IDataSeeding>();
            await objOFDataSeeding.SeedDataAsync();
            return app;
        }
        public static WebApplication UseExceptionHandelingMiddleware(this WebApplication app) 
        {
            app.UseMiddleware<Middlewares.GlobalExceptionHandlingMiddleware>();
            return app;
        }
        public static WebApplication UseSwaggerMiddleWares(this WebApplication app)
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            return app;
        }

    }
}
