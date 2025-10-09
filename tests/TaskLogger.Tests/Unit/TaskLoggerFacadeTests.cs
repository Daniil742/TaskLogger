using Moq;
using TaskLogger.Core;
using TaskLogger.Core.Interfaces;
using TaskLogger.Core.Models;
using TaskLogger.Tests.Helpers;

namespace TaskLogger.Tests.Unit;

public class TaskLoggerFacadeTests
{
    [Fact]
    public void Configure_WithCustomLogger_ShouldUseCustomInstance()
    {
        // Arrange
        var mockLogger = new Mock<ITaskLogger>();
        var originalInstance = Core.TaskLogger.Instance;

        // Act
        Core.TaskLogger.Configure(() => mockLogger.Object);

        // Assert
        Assert.Equal(mockLogger.Object, Core.TaskLogger.Instance);

        // Cleanup
        Core.TaskLogger.Configure(() => originalInstance);
    }

    [Fact]
    public void LogLevel_ShouldSetAndGetCorrectly()
    {
        // Arrange
        var originalLevel = Core.TaskLogger.LogLevel;

        try
        {
            // Act & Assert
            Core.TaskLogger.LogLevel = TaskLogLevel.None;
            Assert.Equal(TaskLogLevel.None, Core.TaskLogger.LogLevel);

            Core.TaskLogger.LogLevel = TaskLogLevel.Pending;
            Assert.Equal(TaskLogLevel.Pending, Core.TaskLogger.LogLevel);
        }
        finally
        {
            Core.TaskLogger.LogLevel = originalLevel;
        }
    }

    [Fact]
    public void GetLogEntries_ShouldCallInstanceMethod()
    {
        // Arrange
        var mockLogger = new Mock<ITaskLogger>();
        Core.TaskLogger.Configure(() => mockLogger.Object);

        // Act
        var entries = Core.TaskLogger.GetLogEntries();

        // Assert
        mockLogger.Verify(x => x.GetLogEntries(), Times.Once);
    }

    [Fact]
    public async Task Log_ExtensionMethod_ShouldCallInstanceMethod()
    {
        // Arrange
        var mockLogger = new Mock<ITaskLogger>();
        var task = Task.CompletedTask;
        var (memberName, filePath, lineNumber) = TestHelpers.GetCallerInfo();

        Core.TaskLogger.Configure(() => mockLogger.Object);
        mockLogger.Setup(x => x.Log(It.IsAny<Task>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()))
                 .Returns(Task.CompletedTask);

        // Act
        await task.Log("test-tag", memberName, filePath, lineNumber);

        // Assert
        mockLogger.Verify(x => x.Log(task, "test-tag", memberName, filePath, lineNumber), Times.Once);
    }

    [Fact]
    public async Task Log_GenericExtensionMethod_ShouldCallInstanceMethod()
    {
        // Arrange
        var mockLogger = new Mock<ITaskLogger>();
        var task = Task.FromResult(42);
        var (memberName, filePath, lineNumber) = TestHelpers.GetCallerInfo();

        Core.TaskLogger.Configure(() => mockLogger.Object);
        mockLogger.Setup(x => x.Log(It.IsAny<Task<int>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()))
                 .ReturnsAsync(42);

        // Act
        var result = await task.Log("test-tag", memberName, filePath, lineNumber);

        // Assert
        mockLogger.Verify(x => x.Log(task, "test-tag", memberName, filePath, lineNumber), Times.Once);
        Assert.Equal(42, result);
    }

    [Fact]
    public void StaticClass_ShouldInitializeWithDefaultLogger()
    {
        // Arrange & Act
        var instance = Core.TaskLogger.Instance;

        // Assert
        Assert.NotNull(instance);
        Assert.IsType<DefaultTaskLogger>(instance);
    }
}
