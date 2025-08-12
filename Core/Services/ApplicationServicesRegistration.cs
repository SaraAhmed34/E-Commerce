using Microsoft.Extensions.Configuration;

namespace Services
{
    public static class ApplicationServicesRegistration
    {
        /// <summary>
        /// Adds User Manager Services
        /// Adds AutoMapper Services
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IServiceManager, ServiceManager>();
            services.AddAutoMapper(typeof(Services.AssemblyReference).Assembly);

            services.Configure<JWTOptions>(configuration.GetSection("JWTOptions"));
            return services;
        }
    }
}
