using Contracts;
using MassTransit;
using TaskService.Models;
using TaskService.Repositories;
using TaskService.Services;

namespace TaskService.Services;

public class TaskServiceManager : ITaskService
{
    private readonly ITaskRepository _repository;
    private readonly IPublishEndpoint _publishEndpoint;

    public TaskServiceManager(
        ITaskRepository repository,
        IPublishEndpoint publishEndpoint)
    {
        _repository = repository;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<List<TaskItem>> GetAllTasksAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<TaskItem?> GetTaskByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task AddTaskAsync(TaskItem task)
    {
        await _repository.AddAsync(task);

        await _publishEndpoint.Publish(
            new TaskCreated(
                task.Id,
                task.Title,
                task.IsCompleted
            ));
    }

    public async Task UpdateTaskAsync(TaskItem task)
    {
        await _repository.UpdateAsync(task);
    }

    public async Task DeleteTaskAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}