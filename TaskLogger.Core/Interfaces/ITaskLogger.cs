using System.Runtime.CompilerServices;
using TaskLogger.Core.Models;

namespace TaskLogger.Core.Interfaces;

public interface ITaskLogger
{
    TaskLogLevel LogLevel { get; set; }

    IEnumerable<TaskLogEntry> GetLogEntries();

    Task Log(
        Task task,
        string tag = null,
        [CallerMemberName] string callerMemberName = null,
        [CallerFilePath] string callerFilePath = null,
        [CallerLineNumber] int callerLineNumber = 0
    );

    Task<TResult> Log<TResult>(
        Task<TResult> task,
        string tag = null,
        [CallerMemberName] string callerMemberName = null,
        [CallerFilePath] string callerFilePath = null,
        [CallerLineNumber] int callerLineNumber = 0
    );
}
