using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskLists.Application.TaskLists;
using TaskLists.Infrastructure.Data;
using TaskLists.Infrastructure.Repositories;

namespace TaskLists.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var conn = configuration.GetConnectionString("Default") 
                   ?? "Host=localhost;Port=5432;Database=tasklists;Username=postgres;Password=1111";

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(conn);
        });

        services.AddScoped<ITaskListRepository, TaskListRepository>();

        return services;
    }
}
