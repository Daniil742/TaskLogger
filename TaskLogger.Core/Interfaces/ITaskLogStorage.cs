using TaskLogger.Core.Models;

namespace TaskLogger.Core.Interfaces;

public interface ITaskLogStorage
{
    void Add(TaskLogEntry entry);
    bool Remove(Task task);
    IEnumerable<TaskLogEntry> GetAll();
    void Clear();
}
