using Domain.Contracts;
using E_Commerce.API.Extension;
using E_Commerce.API.Factories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presistence.Data;
using Presistence.Repositories;
using Services;
using Services.Abstraction.Contracts;
using Services.Implementations;

namespace E_Commerce.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddWebApiServices();

            builder.Services.AddInfrastructureServices(builder.Configuration);
            //builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddCoreServices();

            var app = builder.Build();


          await app.SeedDatabaseAsync();
        app.UseExceptionHandelingMiddleware();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
               app.UseSwaggerMiddleWares();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.UseStaticFiles();


            app.MapControllers();

            app.Run();
        }
    }
}
