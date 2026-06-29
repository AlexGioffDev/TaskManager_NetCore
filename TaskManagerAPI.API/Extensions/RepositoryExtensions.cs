using TaskManagerAPI.Core.Interfaces;
using TaskManagerAPI.Infrastructure.Repositories;

namespace TaskManagerAPI.API.Extensions;

public static class RepositoryExtensions
{
    public static IServiceCollection AddRepositories(
        this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITaskRepository, TaskRepository>();

        return services;
    }
}