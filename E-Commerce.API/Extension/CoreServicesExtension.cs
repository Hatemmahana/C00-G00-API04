using Services;
using Services.Abstraction.Contracts;
using Services.Implementations;

namespace E_Commerce.API.Extension
{
    public static class CoreServicesExtension
    {
        public static IServiceCollection AddCoreServices(this IServiceCollection services)
        {
            services.AddAutoMapper(con => { }, typeof(AssemblyReference));
            services.AddScoped<IServiceManager, ServiceManager>();
            return services;
        }
    }
}
