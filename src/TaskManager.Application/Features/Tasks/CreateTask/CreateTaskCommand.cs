using TaskManager.Domain.Common;
using TaskManager.Domain.Interfaces.Messaging;

namespace TaskManager.Application.Features.Tasks.CreateTask;

public sealed record CreateTaskCommand(
    Guid UserId,
    string Title,
    string? Description,
    DateTime? DueDate
) : ICommand<Result<TaskDto>>;