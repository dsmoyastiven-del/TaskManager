using TaskManager.Domain.Interfaces.Messaging;

namespace TaskManager.Application.Features.Tasks.GetTasks;

public sealed record GetTasksQuery(Guid UserId) : IQuery<IReadOnlyList<TaskDto>>;
