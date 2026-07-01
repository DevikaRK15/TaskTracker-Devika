using System.ComponentModel.DataAnnotations;

namespace TaskService.Models;

public class TaskItem
{
    [Key]
    public int Id { get; set; }

    public required string Title { get; set; }

    public string? Description { get; set; }

    public bool IsCompleted { get; set; }

    public int UserId { get; set; }
}