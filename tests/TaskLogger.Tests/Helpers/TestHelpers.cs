using System.Runtime.CompilerServices;

namespace TaskLogger.Tests.Helpers;

public static class TestHelpers
{
    public static (string memberName, string filePath, int lineNumber) GetCallerInfo(
        [CallerMemberName] string memberName = "",
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0)
    {
        return (memberName, filePath, lineNumber);
    }

    public static async Task<T> SlowTask<T>(T result, int delay = 100)
    {
        await Task.Delay(delay);

        return result;
    }

    public static async Task SlowTask(int delay = 100)
    {
        await Task.Delay(delay);
    }
}
