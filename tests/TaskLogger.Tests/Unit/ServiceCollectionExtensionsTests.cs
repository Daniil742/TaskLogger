using Microsoft.Extensions.DependencyInjection;
using TaskLogger.Core.Extensions;
using TaskLogger.Core.Interfaces;
using TaskLogger.Core.Models;
using TaskLogger.Core.Services;
using TaskLogger.Core.Storage;

namespace TaskLogger.Tests.Unit;

public class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddTaskLogger_ShouldRegisterServices()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddTaskLogger();

        // Assert
        var provider = services.BuildServiceProvider();
        var logger = provider.GetService<ITaskLogger>();
        var storage = provider.GetService<ITaskLogStorage>();

        Assert.NotNull(logger);
        Assert.NotNull(storage);
        Assert.IsType<DefaultTaskLogger>(logger);
        Assert.IsType<InMemoryTaskLogStorage>(storage);
    }

    [Fact]
    public void AddTaskLogger_WithCustomStorage_ShouldRegisterCustomStorage()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddTaskLogger<CustomStorage>();

        // Assert
        var provider = services.BuildServiceProvider();
        var storage = provider.GetService<ITaskLogStorage>();

        Assert.IsType<CustomStorage>(storage);
    }

    [Fact]
    public void AddTaskLogger_WithConfiguration_ShouldApplyOptions()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddTaskLogger(options =>
        {
            options.DefaultLogLevel = TaskLogLevel.None;
        });

        // Assert
        var provider = services.BuildServiceProvider();
        var logger = provider.GetService<ITaskLogger>();

        Assert.NotNull(logger);
        Assert.Equal(TaskLogLevel.None, logger.LogLevel);
    }

    private class CustomStorage : ITaskLogStorage
    {
        public void Add(TaskLogEntry entry) { }
        public void Clear() { }
        public System.Collections.Generic.IEnumerable<TaskLogEntry> GetAll()
            => System.Linq.Enumerable.Empty<TaskLogEntry>();
        public bool Remove(Task task) => false;
    }
}
