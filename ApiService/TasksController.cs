using Microsoft.AspNetCore.Mvc;
using TaskScheduler.Grpc;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly TaskScheduler.Grpc.TaskScheduler.TaskSchedulerClient _grpcClient;

    public TasksController(TaskScheduler.Grpc.TaskScheduler.TaskSchedulerClient grpcClient)
    {
        _grpcClient = grpcClient;
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequest request)
    {
        var grpcRequest = new TaskRequest { Id = request.Id, Name = request.Name };
        var response = await _grpcClient.CreateTaskAsync(grpcRequest);

        if (response.Success)
            return Ok(response.Message);
        else
            return BadRequest(response.Message);
    }

    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> DeleteTask(string id)
    {
        var grpcRequest = new TaskIdRequest { Id = id };
        var response = await _grpcClient.DeleteTaskAsync(grpcRequest);

        if (response.Success)
            return Ok(response.Message);
        else
            return NotFound(response.Message);
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllTasks()
    {
        var response = await _grpcClient.GetAllTasksAsync(new Empty());
        return Ok(response.Tasks);
    }

    [HttpGet("running")]
    public async Task<IActionResult> GetRunningTasks()
    {
        var response = await _grpcClient.GetRunningTasksAsync(new Empty());
        return Ok(response.Tasks);
    }
}

// DTOs for requests
public class CreateTaskRequest
{
    public string? Id { get; set; }
    public string? Name { get; set; }
}
