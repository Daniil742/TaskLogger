using Microsoft.Extensions.DependencyInjection;
using TaskLogger.Core.Configuration;
using TaskLogger.Core.Interfaces;
using TaskLogger.Core.Services;
using TaskLogger.Core.Storage;

namespace TaskLogger.Core.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTaskLogger(this IServiceCollection services,
        Action<TaskLoggerOptions> configure = null)
    {
        var options = new TaskLoggerOptions();
        configure?.Invoke(options);

        services.AddSingleton<ITaskLogStorage, InMemoryTaskLogStorage>();
        services.AddSingleton<ITaskLogger, DefaultTaskLogger>();

        return services;
    }

    public static IServiceCollection AddTaskLogger<TStorage>(this IServiceCollection services)
        where TStorage : class, ITaskLogStorage
    {
        services.AddSingleton<ITaskLogStorage, TStorage>();
        services.AddSingleton<ITaskLogger, DefaultTaskLogger>();
        return services;
    }
}
