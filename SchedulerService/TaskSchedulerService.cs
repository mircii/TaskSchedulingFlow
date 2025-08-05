using Grpc.Core;
using TaskScheduler.Grpc;

public class TaskSchedulerService : TaskScheduler.Grpc.TaskScheduler.TaskSchedulerBase
{
    private readonly InMemoryTaskStore _store;

    public TaskSchedulerService(InMemoryTaskStore store)
    {
        _store = store;
    }

    public override Task<TaskResponse> CreateTask(TaskRequest request, ServerCallContext context)
    {
        var task = new TaskModel { Id = request.Id, Name = request.Name, IsRunning = false };
        bool added = _store.Add(task);

        return Task.FromResult(new TaskResponse
        {
            Success = added,
            Message = added ? "Task created" : "Task already exists"
        });
    }

    public override Task<TaskResponse> DeleteTask(TaskIdRequest request, ServerCallContext context)
    {
        bool removed = _store.Remove(request.Id);

        return Task.FromResult(new TaskResponse
        {
            Success = removed,
            Message = removed ? "Task deleted" : "Task not found"
        });
    }

    public override Task<TasksResponse> GetAllTasks(Empty request, ServerCallContext context)
    {
        var response = new TasksResponse();
        response.Tasks.AddRange(_store.GetAll());
        return Task.FromResult(response);
    }

    public override Task<TasksResponse> GetRunningTasks(Empty request, ServerCallContext context)
    {
        var response = new TasksResponse();
        response.Tasks.AddRange(_store.GetRunning());
        return Task.FromResult(response);
    }
}
