using System.Runtime.CompilerServices;
using TaskLogger.Core.Interfaces;
using TaskLogger.Core.Models;
using TaskLogger.Core.Services;

namespace TaskLogger.Core;

public static class TaskLogger
{
    private static Lazy<ITaskLogger> _instance = new Lazy<ITaskLogger>(
        () => new DefaultTaskLogger()
    );

    public static ITaskLogger Instance => _instance.Value;
    public static TaskLogLevel LogLevel
    {
        get => Instance.LogLevel;
        set => Instance.LogLevel = value;
    }

    public static IEnumerable<TaskLogEntry> GetLogEntries() => Instance.GetLogEntries();

    public static Task Log(
        this Task task,
        string tag = null,
        [CallerMemberName] string callerMemberName = null,
        [CallerFilePath] string callerFilePath = null,
        [CallerLineNumber] int callerLineNumber = 0)
    {
        return Instance.Log(task, tag, callerMemberName, callerFilePath, callerLineNumber);
    }

    public static Task<TResult> Log<TResult>(
        this Task<TResult> task,
        string tag = null,
        [CallerMemberName] string callerMemberName = null,
        [CallerFilePath] string callerFilePath = null,
        [CallerLineNumber] int callerLineNumber = 0)
    {
        return Instance.Log(task, tag, callerMemberName, callerFilePath, callerLineNumber);
    }

    public static void Configure(Func<ITaskLogger> factory)
    {
        _instance = new Lazy<ITaskLogger>(factory);
    }
}
