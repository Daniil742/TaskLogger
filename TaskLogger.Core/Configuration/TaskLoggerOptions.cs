using TaskLogger.Core.Models;

namespace TaskLogger.Core.Configuration;

public class TaskLoggerOptions
{
    public TaskLogLevel DefaultLogLevel { get; set; } = TaskLogLevel.Pending;
}
