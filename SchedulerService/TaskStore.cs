using TaskScheduler.Grpc;
public class InMemoryTaskStore
{
    private readonly Dictionary<string, TaskModel> _tasks = new();

    public bool Add(TaskModel task) => _tasks.TryAdd(task.Id, task);
    public bool Remove(string id) => _tasks.Remove(id);
    public IEnumerable<TaskModel> GetAll() => _tasks.Values;
    public IEnumerable<TaskModel> GetRunning() => _tasks.Values.Where(t => t.IsRunning);
    public TaskModel? Get(string id) => _tasks.TryGetValue(id, out var task) ? task : null;
    public void SetRunning(string id, bool isRunning)
    {
        if (_tasks.TryGetValue(id, out var task))
        {
            task.IsRunning = isRunning;
        }
    }

}