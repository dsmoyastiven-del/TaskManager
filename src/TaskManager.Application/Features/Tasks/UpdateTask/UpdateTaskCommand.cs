using TaskManager.Domain.Common;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces.Messaging;

namespace TaskManager.Application.Features.Tasks.UpdateTask;

public sealed record UpdateTaskCommand(
    Guid Id,
    Guid UserId,
    string Title,
    string? Description,
    DateTime? DueDate,
    TaskItemStatus Status
) : ICommand<Result<TaskDto>>;
