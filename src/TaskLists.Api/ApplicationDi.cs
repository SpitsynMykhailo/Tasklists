using TaskLists.Application.TaskLists.Interfaces;
using TaskLists.Application.TaskLists;

namespace TaskLists.Api;

public static class ApplicationDi
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ITaskListService, TaskListService>();
        return services;
    }
}
