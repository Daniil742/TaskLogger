using Microsoft.Extensions.Options;
using Moq;
using TaskLogger.Core.Configuration;
using TaskLogger.Core.Interfaces;
using TaskLogger.Core.Models;
using TaskLogger.Core.Services;

namespace TaskLogger.Tests.Unit;

public class DefaultTaskLoggerTests
{
    private readonly Mock<ITaskLogStorage> _storageMock;
    private readonly IOptions<TaskLoggerOptions> _options;

    public DefaultTaskLoggerTests()
    {
        _storageMock = new Mock<ITaskLogStorage>();
        _options = Options.Create(new TaskLoggerOptions { DefaultLogLevel = TaskLogLevel.Pending });
    }

    private DefaultTaskLogger CreateLogger(TaskLogLevel level)
    {
        var options = Options.Create(new TaskLoggerOptions { DefaultLogLevel = level });

        return new DefaultTaskLogger(_storageMock.Object, options);
    }

    [Fact]
    public void Log_WhenLogLevelIsNone_ShouldNotAddToStorage()
    {
        // Arrange
        var logger = CreateLogger(TaskLogLevel.None);
        var task = Task.CompletedTask;

        // Act
        logger.Log(task);

        // Assert
        _storageMock.Verify(s => s.Add(It.IsAny<TaskLogEntry>()), Times.Never);
    }

    [Fact]
    public void Log_WhenLogLevelIsPending_ShouldAddToStorage()
    {
        // Arrange
        var logger = CreateLogger(TaskLogLevel.Pending);
        var task = Task.CompletedTask;

        // Act
        logger.Log(task, "test-tag");

        // Assert
        _storageMock.Verify(s => s.Add(It.Is<TaskLogEntry>(e => e.Task == task && e.Tag == "test-tag")), Times.Once);
    }

    [Fact]
    public async Task Log_WhenTaskCompletes_ShouldRemoveFromStorage()
    {
        // Arrange
        var tcs = new TaskCompletionSource<bool>();
        var logger = CreateLogger(TaskLogLevel.Pending);

        // Act
        logger.Log(tcs.Task);

        // Assert
        _storageMock.Verify(s => s.Add(It.IsAny<TaskLogEntry>()), Times.Once);

        // Act
        tcs.SetResult(true);
        await Task.Delay(20);

        // Assert
        _storageMock.Verify(s => s.Remove(tcs.Task), Times.Once);
    }

    [Fact]
    public async Task Log_GenericTask_ShouldReturnOriginalTaskWithResult()
    {
        // Arrange
        var logger = CreateLogger(TaskLogLevel.Pending);
        var expectedResult = "hello world";
        var task = Task.FromResult(expectedResult);

        // Act
        var returnedTask = logger.Log(task);
        var actualResult = await returnedTask;

        // Assert
        Assert.Same(task, returnedTask);
        Assert.Equal(expectedResult, actualResult);
    }
}
