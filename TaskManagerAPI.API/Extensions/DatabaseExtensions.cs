using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Infrastructure.Data;

namespace TaskManagerAPI.API.Extensions;

public static class DatabaseExtensions
{
    public static IServiceCollection AddDatabaseServices(
        this IServiceCollection services, IConfiguration configuration
    )
    {
        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
        return services;
    }


}