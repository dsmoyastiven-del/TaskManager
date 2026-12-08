using TaskManager.Domain.Entities;

namespace TaskManager.Application.Features.Tasks;

public sealed record TaskDto(
    Guid Id,
    string Title,
    string? Description,
    string Status,
    DateTime CreatedAt,
    DateTime? DueDate
)
{
    public static TaskDto FromEntity(TaskItem task) => new(
        task.Id,
        task.Title,
        task.Description,
        task.Status.ToString(),
        task.CreatedAt,
        task.DueDate
    );
}