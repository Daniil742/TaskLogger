using Microsoft.Extensions.Options;
using System.Runtime.CompilerServices;
using TaskLogger.Core.Configuration;
using TaskLogger.Core.Interfaces;
using TaskLogger.Core.Models;
using TaskLogger.Core.Storage;

[assembly: InternalsVisibleTo("TaskLogger.Tests")]
namespace TaskLogger.Core.Services;

internal class DefaultTaskLogger : ITaskLogger
{
    private readonly ITaskLogStorage _storage;

    public TaskLogLevel LogLevel { get; set; }

    public DefaultTaskLogger(ITaskLogStorage storage, IOptions<TaskLoggerOptions> options)
    {
        _storage = storage ?? new InMemoryTaskLogStorage();
        LogLevel = options.Value.DefaultLogLevel;
    }

    public IEnumerable<TaskLogEntry> GetLogEntries() =>
        _storage.GetAll();

    public Task Log(
        Task task,
        string tag = null,
        [CallerMemberName] string callerMemberName = null,
        [CallerFilePath] string callerFilePath = null,
        [CallerLineNumber] int callerLineNumber = 0)
    {
        if (LogLevel == TaskLogLevel.None)
            return task;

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

        WatchTaskForCompletion(task);

        return task;
    }

    public Task<TResult> Log<TResult>(
        Task<TResult> task,
        string tag = null,
        [CallerMemberName] string callerMemberName = null,
        [CallerFilePath] string callerFilePath = null,
        [CallerLineNumber] int callerLineNumber = 0)
    {
        Log((Task)task, tag, callerMemberName, callerFilePath, callerLineNumber);

        return task;
    }

    private async void WatchTaskForCompletion(Task task)
    {
        try
        {
            await task;
        }
        catch
        {
        }
        finally
        {
            _storage.Remove(task);
        }
    }
}
