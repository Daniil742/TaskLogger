using Moq;
using TaskLogger.Core.Interfaces;
using TaskLogger.Core.Models;
using TaskLogger.Tests.Helpers;

namespace TaskLogger.Tests.Unit;

public class DefaultTaskLoggerTests
{
    private readonly Mock<ITaskLogStorage> _storageMock;
    private readonly DefaultTaskLogger _logger;

    public DefaultTaskLoggerTests()
    {
        _storageMock = new Mock<ITaskLogStorage>();
        _logger = new DefaultTaskLogger(_storageMock.Object);
    }

    [Fact]
    public void Constructor_WithNullStorage_ShouldUseInMemoryStorage()
    {
        // Act
        var logger = new DefaultTaskLogger(null);

        // Assert
        Assert.NotNull(logger);
    }

    [Fact]
    public async Task LogAsync_WhenLogLevelIsNone_ShouldNotLog()
    {
        // Arrange
        _logger.LogLevel = TaskLogLevel.None;
        var task = Task.CompletedTask;

        // Act
        await _logger.LogAsync(task);

        // Assert
        _storageMock.Verify(x => x.Add(It.IsAny<TaskLogEntry>()), Times.Never);
    }

    [Fact]
    public async Task LogAsync_WhenLogLevelIsPending_ShouldLogTask()
    {
        // Arrange
        _logger.LogLevel = TaskLogLevel.Pending;
        var task = Task.CompletedTask;
        var (memberName, filePath, lineNumber) = TestHelpers.GetCallerInfo();

        // Act
        await _logger.LogAsync(task, "test-tag", memberName, filePath, lineNumber);

        // Assert
        _storageMock.Verify(x => x.Add(It.Is<TaskLogEntry>(e =>
            e.Task == task &&
            e.Tag == "test-tag" &&
            e.CallerMemberName == memberName &&
            e.CallerFilePath == filePath &&
            e.CallerLineNumber == lineNumber
        )), Times.Once);
    }

    [Fact]
    public async Task LogAsync_WhenTaskCompletes_ShouldRemoveFromStorage()
    {
        // Arrange
        _logger.LogLevel = TaskLogLevel.Pending;
        var task = TestHelpers.SlowTask();

        // Act
        await _logger.LogAsync(task);
        await task; // Wait for completion

        // Give some time for the continuation to execute
        await Task.Delay(50);

        // Assert
        _storageMock.Verify(x => x.Remove(task), Times.Once);
    }

    [Fact]
    public async Task LogAsync_Generic_ShouldReturnTaskResult()
    {
        // Arrange
        _logger.LogLevel = TaskLogLevel.Pending;
        var expectedResult = "test-result";
        var task = Task.FromResult(expectedResult);

        // Act
        var result = await _logger.LogAsync(task);

        // Assert
        Assert.Equal(expectedResult, result);
    }

    [Fact]
    public void GetLogEntries_ShouldReturnStorageEntries()
    {
        // Arrange
        var expectedEntries = new List<TaskLogEntry>
            {
                new TaskLogEntry { Task = Task.CompletedTask, Tag = "test1" },
                new TaskLogEntry { Task = Task.CompletedTask, Tag = "test2" }
            };

        _storageMock.Setup(x => x.GetAll()).Returns(expectedEntries);

        // Act
        var entries = _logger.GetLogEntries();

        // Assert
        Assert.Equal(2, entries.Count());
        Assert.Equal(expectedEntries, entries);
    }

    [Fact]
    public async Task LogAsync_ShouldHandleMultipleTasks()
    {
        // Arrange
        _logger.LogLevel = TaskLogLevel.Pending;
        var tasks = new List<Task>();

        for (int i = 0; i < 5; i++)
        {
            tasks.Add(Task.CompletedTask);
        }

        // Act
        foreach (var task in tasks)
        {
            await _logger.LogAsync(task, $"tag-{tasks.IndexOf(task)}");
        }

        // Assert
        _storageMock.Verify(x => x.Add(It.IsAny<TaskLogEntry>()), Times.Exactly(5));
    }
}
