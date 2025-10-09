namespace TaskLogger.Core.Models;

public sealed class TaskLogEntry
{
    public Task Task { get; internal set; }
    public string Tag { get; internal set; } = "none";
    public DateTime LogTime { get; internal set; }
    public string CallerMemberName { get; internal set; }
    public string CallerFilePath { get; internal set; }
    public int CallerLineNumber { get; internal set; }

    public override string ToString()
    {
        return String.Format("LogTime={0}, Tag={1}, Member={2}, File={3}({4})",
            LogTime, Tag, CallerMemberName, CallerFilePath, CallerLineNumber);
    }
}
