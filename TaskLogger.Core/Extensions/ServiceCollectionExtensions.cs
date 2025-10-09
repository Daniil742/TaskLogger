using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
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
        services.AddOptions();

        if (configure != null)
            services.Configure(configure);

        services.TryAddSingleton<ITaskLogStorage, InMemoryTaskLogStorage>();
        services.TryAddSingleton<ITaskLogger, DefaultTaskLogger>();

        return services;
    }

    public static IServiceCollection AddTaskLogger<TStorage>(this IServiceCollection services,
        Action<TaskLoggerOptions> configure = null) where TStorage : class, ITaskLogStorage
    {
        services.AddOptions();

        if (configure != null)
            services.Configure(configure);

        services.TryAddSingleton<ITaskLogStorage, TStorage>();
        services.TryAddSingleton<ITaskLogger, DefaultTaskLogger>();

        return services;
    }
}
