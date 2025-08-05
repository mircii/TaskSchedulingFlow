using Microsoft.AspNetCore.Mvc;

namespace ApiService.Controllers;

[ApiController]
[Route("[controller]")]
public class TasksController : ControllerBase
{
    private readonly TaskPublisher _publisher;

    public TasksController(TaskPublisher publisher)
    {
        _publisher = publisher;
    }

    [HttpPost("{id}/schedule")]
    public async Task<IActionResult> ScheduleTask(string id)
    {
        await _publisher.ScheduleTaskAsync(id);
        return Ok(new { message = $"Task {id} scheduled" });
    }

    [HttpPost("{id}/unschedule")]
    public async Task<IActionResult> UnscheduleTask(string id)
    {
        await _publisher.UnscheduleTaskAsync(id);
        return Ok(new { message = $"Task {id} unscheduled" });
    }
}