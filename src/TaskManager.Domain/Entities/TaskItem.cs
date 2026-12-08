using TaskManager.Domain.Common;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

public class TaskItem
{
    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public string? Description { get; private set; }
    public TaskItemStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? DueDate { get; private set; }
    public Guid UserId { get; private set; }

    private TaskItem()
    {
        // Required by EF Core
    }
    public static Result<TaskItem> Create(Guid userId, string title, string? description, DateTime? dueDate)
    {
        var validation = Validate(title);
        if(validation is not null)
        {
            return Result<TaskItem>.Failure(validation);
        }

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = title,
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            Status = TaskItemStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            DueDate = dueDate
        };
        return Result<TaskItem>.Success(task);
    }
    public Result<TaskItem> Update(string title, string? description, DateTime? dueDate, TaskItemStatus status)
    {
        var validation = Validate(title);
        if(validation is not null)
            return Result<TaskItem>.Failure(validation);
        
        if(!Enum.IsDefined(status))
            return Result<TaskItem>.Failure("estado de la tarea inválido.");

        Title = title;
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        DueDate = dueDate;
        Status = status;
        return Result<TaskItem>.Success(this);
    }
    private static string? Validate(string title)
    {
        if(string.IsNullOrWhiteSpace(title))
            return "El título de la tarea no puede estar vacío.";
        if(title.Trim().Length > 200)
            return "El título de la tarea no puede exceder los 200 caracteres.";
        return null;
    }
}