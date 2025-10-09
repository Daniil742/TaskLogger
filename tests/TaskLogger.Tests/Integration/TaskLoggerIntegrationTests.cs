using TaskLogger.Core.Models;
using TaskLogger.Core;
using TaskLogger.Tests.Helpers;

namespace TaskLogger.Tests.Integration;

public class TaskLoggerIntegrationTests
{
    [Fact]
    public async Task CompleteWorkflow_ShouldTrackTasksCorrectly()
    {
        // Arrange
        Core.TaskLogger.ResetToDefault();
        Core.TaskLogger.LogLevel = TaskLogLevel.Pending;

        // Act - Start multiple tasks
        var task1 = TestHelpers.SlowTask(50).Log("slow-task");
        var task2 = Task.Run(() => 42).Log("compute-task");
        var task3 = Task.CompletedTask.Log("completed-task");

        // Get entries while tasks are running
        var runningEntries = Core.TaskLogger.GetLogEntries().ToList();

        // Wait for completion
        await Task.WhenAll(task1, task2, task3);
        await Task.Delay(100); // Give time for cleanup

        // Get entries after completion
        var completedEntries = Core.TaskLogger.GetLogEntries().ToList();

        // Assert
        Assert.Equal(3, runningEntries.Count);
        Assert.Contains(runningEntries, e => e.Tag == "slow-task");
        Assert.Contains(runningEntries, e => e.Tag == "compute-task");
        Assert.Contains(runningEntries, e => e.Tag == "completed-task");

        // All tasks should be removed after completion
        Assert.Empty(completedEntries);
    }

    [Fact]
    public async Task TaskWithException_ShouldStillBeRemoved()
    {
        // Arrange
        Core.TaskLogger.ResetToDefault();
        Core.TaskLogger.LogLevel = TaskLogLevel.Pending;

        // Act
        var faultedTask = Task.Run(() =>
            throw new Exception("Test exception"))
            .Log("faulted-task");

        // Wait for exception and cleanup
        await Task.Delay(100);

        var entries = Core.TaskLogger.GetLogEntries().ToList();

        // Assert
        Assert.Empty(entries); // Should be removed despite exception
    }

    [Fact]
    public void StaticMethods_ShouldWorkWithoutExplicitConfiguration()
    {
        // Arrange & Act - This tests the default configuration
        var task = Task.CompletedTask.Log("test");
        var entries = Core.TaskLogger.GetLogEntries();

        // Assert
        Assert.NotNull(entries);
    }
}
