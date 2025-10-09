using System.Collections.Concurrent;
using TaskLogger.Core.Interfaces;
using TaskLogger.Core.Models;

namespace TaskLogger.Core.Storage;

internal class InMemoryTaskLogStorage : ITaskLogStorage
{
    private readonly ConcurrentDictionary<Task, TaskLogEntry> _storage = new();

    public void Add(TaskLogEntry entry) =>
        _storage[entry.Task] = entry;

    public bool Remove(Task task) =>
        _storage.TryRemove(task, out _);

    public IEnumerable<TaskLogEntry> GetAll() =>
        _storage.Values;

    public void Clear() =>
        _storage.Clear();
}
