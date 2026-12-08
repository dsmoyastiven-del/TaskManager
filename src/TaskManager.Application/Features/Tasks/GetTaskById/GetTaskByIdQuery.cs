using TaskManager.Domain.Common;
using TaskManager.Domain.Interfaces.Messaging;

namespace TaskManager.Application.Features.Tasks.GetTaskById;

public sealed record GetTaskByIdQuery(Guid Id, Guid UserId) : IQuery<Result<TaskDto>>;
