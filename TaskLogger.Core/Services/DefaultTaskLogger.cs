using System.Runtime.CompilerServices;
using TaskLogger.Core.Interfaces;
using TaskLogger.Core.Models;
using TaskLogger.Core.Storage;

namespace TaskLogger.Core.Services;

internal class DefaultTaskLogger : ITaskLogger
{
    private readonly ITaskLogStorage _storage;

    public TaskLogLevel LogLevel { get; set; } = TaskLogLevel.Pending;

    public DefaultTaskLogger(ITaskLogStorage storage = null)
    {
        _storage = storage ?? new InMemoryTaskLogStorage();
    }

    public IEnumerable<TaskLogEntry> GetLogEntries() =>
        _storage.GetAll();

    public async Task Log(
        Task task,
        string tag = null,
        [CallerMemberName] string callerMemberName = null,
        [CallerFilePath] string callerFilePath = null,
        [CallerLineNumber] int callerLineNumber = 0)
    {
        if (LogLevel == TaskLogLevel.None)
            return;

        var logEntry = new TaskLogEntry
        {
            Task = task,
            LogTime = DateTime.Now,
            Tag = tag,
            CallerMemberName = callerMemberName,
            CallerFilePath = callerFilePath,
            CallerLineNumber = callerLineNumber
        };

        _storage.Add(logEntry);

        task.ContinueWith(t =>
        {
            _storage.Remove(t);
        }, TaskContinuationOptions.ExecuteSynchronously);
    }

    public async Task<TResult> Log<TResult>(
        Task<TResult> task,
        string tag = null,
        [CallerMemberName] string callerMemberName = null,
        [CallerFilePath] string callerFilePath = null,
        [CallerLineNumber] int callerLineNumber = 0)
    {
        return await (Task<TResult>)Log((Task)task, tag, callerMemberName, callerFilePath, callerLineNumber);
    }
}
