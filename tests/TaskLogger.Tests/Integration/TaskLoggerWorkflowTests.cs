using TaskLogger.Core.Models;
using TaskLogger.Core;
using TaskLogger.Tests.Helpers;
using TaskLogger.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using TaskLogger.Core.Extensions;
using Castle.Core.Logging;

namespace TaskLogger.Tests.Integration;

public class TaskLoggerWorkflowTests
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ITaskLogger _taskLogger;

    public TaskLoggerWorkflowTests()
    {
        var services = new ServiceCollection();

        services.AddTaskLogger();

        _serviceProvider = services.BuildServiceProvider();
        _taskLogger = _serviceProvider.GetRequiredService<ITaskLogger>();
    }

    [Fact]
    public async Task Log_WhenTasksRunAndComplete_ShouldTrackAndRemoveEntries()
    {
        // Arrange
        var task1 = TestHelpers.SlowTask(delay: 50);
        var task2 = TestHelpers.SlowTask(result: 42, delay: 70);

        // Act
        _taskLogger.Log(task1, "slow-task");
        _taskLogger.Log(task2, "compute-task");

        var runningEntries = _taskLogger.GetLogEntries().ToList();
        Assert.Equal(2, runningEntries.Count);
        Assert.Contains(runningEntries, e => e.Tag == "slow-task");
        Assert.Contains(runningEntries, e => e.Tag == "compute-task");

        await Task.WhenAll(task1, task2);

        await Task.Delay(20);

        // Assert
        var completedEntries = _taskLogger.GetLogEntries().ToList();
        Assert.Empty(completedEntries);
    }

    [Fact]
    public async Task Log_WhenTaskFails_ShouldStillBeRemovedFromTracking()
    {
        // Arrange
        var failingTask = Task.Run(() => throw new InvalidOperationException("Test failure"));

        // Act
        _taskLogger.Log(failingTask, "failing-task");

        // Assert
        Assert.Single(_taskLogger.GetLogEntries());

        await Assert.ThrowsAsync<InvalidOperationException>(async () => await failingTask);

        await Task.Delay(20);

        // Assert
        Assert.Empty(_taskLogger.GetLogEntries());
    }
}
