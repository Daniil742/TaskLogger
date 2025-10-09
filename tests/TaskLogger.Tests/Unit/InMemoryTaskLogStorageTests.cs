using TaskLogger.Core.Models;

namespace TaskLogger.Tests.Unit;

public class InMemoryTaskLogStorageTests
{
    private readonly InMemoryTaskLogStorage _storage;

    public InMemoryTaskLogStorageTests()
    {
        _storage = new InMemoryTaskLogStorage();
    }

    [Fact]
    public void Add_ShouldStoreEntry()
    {
        // Arrange
        var task = Task.CompletedTask;
        var entry = new TaskLogEntry { Task = task, Tag = "test" };

        // Act
        _storage.Add(entry);
        var entries = _storage.GetAll();

        // Assert
        Assert.Single(entries);
        Assert.Equal(entry, entries.First());
    }

    [Fact]
    public void Remove_ExistingTask_ShouldRemoveEntry()
    {
        // Arrange
        var task = Task.CompletedTask;
        var entry = new TaskLogEntry { Task = task };
        _storage.Add(entry);

        // Act
        var result = _storage.Remove(task);
        var entries = _storage.GetAll();

        // Assert
        Assert.True(result);
        Assert.Empty(entries);
    }

    [Fact]
    public void Remove_NonExistingTask_ShouldReturnFalse()
    {
        // Arrange
        var task = Task.CompletedTask;

        // Act
        var result = _storage.Remove(task);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Clear_ShouldRemoveAllEntries()
    {
        // Arrange
        _storage.Add(new TaskLogEntry { Task = Task.CompletedTask, Tag = "test1" });
        _storage.Add(new TaskLogEntry { Task = Task.CompletedTask, Tag = "test2" });

        // Act
        _storage.Clear();
        var entries = _storage.GetAll();

        // Assert
        Assert.Empty(entries);
    }

    [Fact]
    public void GetAll_ShouldReturnAllEntries()
    {
        // Arrange
        var entry1 = new TaskLogEntry { Task = Task.CompletedTask, Tag = "test1" };
        var entry2 = new TaskLogEntry { Task = Task.CompletedTask, Tag = "test2" };

        _storage.Add(entry1);
        _storage.Add(entry2);

        // Act
        var entries = _storage.GetAll().ToList();

        // Assert
        Assert.Equal(2, entries.Count);
        Assert.Contains(entry1, entries);
        Assert.Contains(entry2, entries);
    }

    [Fact]
    public void ConcurrentAccess_ShouldBeThreadSafe()
    {
        // Arrange
        var tasks = Enumerable.Range(0, 1000).Select(i =>
            Task.Run(() =>
            {
                var task = new Task(() => { });
                var entry = new TaskLogEntry { Task = task, Tag = $"tag-{i}" };
                _storage.Add(entry);

                if (i % 2 == 0)
                {
                    _storage.Remove(task);
                }
            })
        ).ToArray();

        // Act
        Task.WaitAll(tasks);
        var entries = _storage.GetAll();

        // Assert - Should not throw and should have correct count
        Assert.Equal(500, entries.Count());
    }
}
