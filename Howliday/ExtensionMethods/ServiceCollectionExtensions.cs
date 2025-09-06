using Microsoft.EntityFrameworkCore;

namespace Howliday.ExtensionMethods
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection ConfigureSQLite(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<HowlidayDbContext>(
                options => options.UseSqlite(configuration.GetConnectionString(AppSettings.DatabaseConnectionString))
            );

            return services;
        }
    }
}
