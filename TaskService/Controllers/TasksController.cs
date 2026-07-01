using Microsoft.AspNetCore.Mvc;
using TaskService.Models;
using TaskService.Services;


namespace TaskService.Controllers;


[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{

    private readonly ITaskService _service;


    public TasksController(
        ITaskService service)
    {
        _service = service;
    }


    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllTasksAsync());
    }


    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _service.GetTaskByIdAsync(id);

        if (task == null)
            return NotFound();

        return Ok(task);
    }


    [HttpPost]
    public async Task<IActionResult> Create(TaskItem task)
    {
        await _service.AddTaskAsync(task);

        return Ok(task);
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        TaskItem task)
    {
        task.Id = id;

        await _service.UpdateTaskAsync(task);

        return Ok(task);
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteTaskAsync(id);

        return NoContent();
    }
}